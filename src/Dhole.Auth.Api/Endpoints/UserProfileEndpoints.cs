using System.Text.Json;
using CustomCodeFramework.Messaging.Outbox;
using Dhole.Auth.Api.Extensions;
using Dhole.Auth.Api.Authorization;
using Dhole.Auth.Persistence.DbContexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Dhole.Auth.Api.Endpoints;

/// <summary>Private, owner-only appearance and UI preferences. Identity and credentials remain in Users.</summary>
public static partial class UserProfileEndpoints
{
    public const string ProfileChangedEvent = "auth.user_profile.changed.v1";
    public static string SerializeProfileChanged(Guid user, Guid eventId) => JsonSerializer.Serialize(new
    {
        userId = user.ToString("D"),
        eventId = eventId.ToString("D")
    });

    private const int ImageLimit = 1024 * 1024;
    private const int BackgroundLimit = 25 * ImageLimit;
    private static readonly Dictionary<string, string[]> Sections = new(StringComparer.Ordinal)
    {
        ["theme"] = ["mode", "liquidBlur", "textColors", "primaryColor", "glassEnabled", "glassOpacity"],
        ["avatar"] = ["automatic", "expression"],
        ["mascot"] = ["name", "movement", "accessories", "visible", "position"],
        ["background"] = ["overlayOpacity", "fileName"],
        ["locale"] = ["locale"],
        ["shortcuts"] = ["shortcuts"],
        ["workspace"] = ["sidebarCollapsed", "splitRatio", "dashboardRole"],
        ["notifications"] = ["preferences"]
    };

    public static IEndpointRouteBuilder MapUserProfileEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth/profile/me").WithTags("User profile")
            .RequireAuthorization();

        group.MapGet("", async (HttpContext http, ServiceDbContext db, CancellationToken ct) =>
        {
            var user = await OwnerAsync(http, db, ct, read: true);
            if (user is null) return Results.Forbid();
            return await ReadProfileAsync(db, user.Value, ct, http.IsImpersonating(), includePersonalThemes: true);
        }).RequireScope(GranularIdentityScopeNames.ProfileMeView);

        group.MapPut("/preferences/{section}", async (string section, JsonElement patch,
            HttpContext http, ServiceDbContext db, CancellationToken ct) =>
        {
            var user = await OwnerAsync(http, db, ct);
            if (user is null) return Results.Forbid();
            if (!IsValidPatch(section, patch)) return Results.BadRequest(new { code = "AUTH_PROFILE_INVALID_PREFERENCES" });
            var json = patch.GetRawText();
            async Task<int> WriteLegacyAsync() => await db.Database.ExecuteSqlRawAsync("""
                    INSERT INTO auth."UserProfiles" AS p ("UserId", "Preferences")
                    VALUES ({0}, jsonb_build_object(CAST({1} AS text), CAST({2} AS jsonb)))
                    ON CONFLICT ("UserId") DO UPDATE SET
                        "Preferences" = jsonb_set(p."Preferences", ARRAY[CAST({1} AS text)],
                            COALESCE(p."Preferences" -> CAST({1} AS text), '{{}}'::jsonb) || CAST({2} AS jsonb), true),
                        "Revision" = p."Revision" + 1, "UpdatedAtUtc" = now()
                    WHERE p."Preferences" -> CAST({1} AS text) IS DISTINCT FROM
                        COALESCE(p."Preferences" -> CAST({1} AS text), '{{}}'::jsonb) || CAST({2} AS jsonb)
                    """, [user.Value, section, json], ct);
            if (section is "theme" or "background")
            {
                await MutateAppearanceAsync(db, user.Value, async () =>
                {
                    var id = await LegacyAppearanceTargetAsync(db, user.Value, ct);
                    if (id == Guid.Empty) return await WriteLegacyAsync();
                    var column = section == "theme" ? "\"Theme\"" : "\"Background\"";
                    return await db.Database.ExecuteSqlRawAsync(
                        "UPDATE auth.\"AppearanceThemes\" SET " + column + " = " + column + " || CAST({2} AS jsonb)," +
                        " \"UpdatedAt\" = now(), \"Version\" = \"Version\" + 1 WHERE \"UserId\" = {0} AND \"Id\" = {1}",
                        [user.Value, id, json], ct);
                }, ct);
            }
            else await MutateAsync(db, user.Value, WriteLegacyAsync, ct);
            return Results.NoContent();
        }).RequireScope(GranularIdentityScopeNames.ProfilePreferencesEdit).WithMetadata(new RequestSizeLimitAttribute(128 * 1024));

        group.MapGet("/images/{kind}", async (string kind, HttpContext http,
            ServiceDbContext db, CancellationToken ct) =>
        {
            var user = await OwnerAsync(http, db, ct, read: true);
            if (user is null) return Results.Forbid();
            var column = ImageColumn(kind);
            if (column is null) return Results.NotFound();
            // Column is from the closed mapping below, never from request input.
            if (kind == "background")
                return await ReadBackgroundAsync(db, http, user.Value, null, ct);
            var rows = await db.Database.SqlQueryRaw<byte[]>(
                "SELECT " + column + " AS \"Value\" FROM auth.\"UserProfiles\" WHERE \"UserId\" = {0} AND " + column + " IS NOT NULL",
                user.Value).ToListAsync(ct);
            return ImageResult(http, rows.SingleOrDefault());
        }).RequireScope(GranularIdentityScopeNames.ProfileImagesView);

        group.MapPut("/images/{kind}", async (string kind, HttpContext http,
            ServiceDbContext db, CancellationToken ct) =>
        {
            var user = await OwnerAsync(http, db, ct);
            if (user is null) return Results.Forbid();
            var column = ImageColumn(kind);
            if (column is null) return Results.NotFound();
            var max = kind == "background" ? BackgroundLimit : ImageLimit;
            if (http.Request.ContentLength > max) return Results.StatusCode(413);
            var data = await ReadImageAsync(http.Request.Body, max, ct);
            if (data is null) return Results.StatusCode(413);
            if (!IsValidImage(data, http.Request.ContentType))
                return Results.BadRequest(new { code = "AUTH_PROFILE_INVALID_IMAGE" });
            if (kind == "background")
            {
                await MutateAppearanceAsync(db, user.Value, () => WriteLegacyBackgroundAsync(db, user.Value, data, ct), ct);
                return Results.NoContent();
            }
            var versionColumn = ImageVersionColumn(kind);
            await MutateAsync(db, user.Value, async () =>
                await db.Database.ExecuteSqlRawAsync(
                    "INSERT INTO auth.\"UserProfiles\" AS p (\"UserId\", " + column + ", " + versionColumn + ") VALUES ({0}, {1}, 1) " +
                    "ON CONFLICT (\"UserId\") DO UPDATE SET " + column + " = EXCLUDED." + column +
                    ", " + versionColumn + " = p." + versionColumn + " + 1, \"Revision\" = p.\"Revision\" + 1, \"UpdatedAtUtc\" = now() WHERE p." + column +
                    " IS DISTINCT FROM EXCLUDED." + column, new object[] { user.Value, data }, ct), ct);
            return Results.NoContent();
        }).RequireScope(GranularIdentityScopeNames.ProfileImagesEdit).WithMetadata(new RequestSizeLimitAttribute(BackgroundLimit));

        group.MapDelete("/images/{kind}", async (string kind, HttpContext http,
            ServiceDbContext db, CancellationToken ct) =>
        {
            var user = await OwnerAsync(http, db, ct);
            if (user is null) return Results.Forbid();
            var column = ImageColumn(kind);
            if (column is null) return Results.NotFound();
            if (kind == "background")
            {
                await MutateAppearanceAsync(db, user.Value, () => WriteLegacyBackgroundAsync(db, user.Value, null, ct), ct);
                return Results.NoContent();
            }
            var versionColumn = ImageVersionColumn(kind);
            await MutateAsync(db, user.Value, async () =>
                await db.Database.ExecuteSqlRawAsync(
                    "UPDATE auth.\"UserProfiles\" SET " + column + " = NULL, " + versionColumn + " = " + versionColumn + " + 1, \"Revision\" = \"Revision\" + 1, " +
                    "\"UpdatedAtUtc\" = now() WHERE \"UserId\" = {0} AND " + column + " IS NOT NULL",
                    new object[] { user.Value }, ct), ct);
            return Results.NoContent();
        }).RequireScope(GranularIdentityScopeNames.ProfileImagesDelete);
        MapAppearanceThemes(group);
        return app;
    }

    // The impersonation token represents the target. Writes still require the original owner session.
    internal static async Task<IResult> ReadProfileAsync(ServiceDbContext db, Guid user, CancellationToken ct,
        bool impersonating = false, bool includePersonalThemes = false)
    {
        var rows = await db.Database.SqlQueryRaw<string>("""
            SELECT jsonb_build_object('preferences',
                (CASE WHEN {1} THEN jsonb_build_object('avatar', COALESCE(p."Preferences" -> 'avatar', '{{}}'::jsonb),
                    'mascot', COALESCE(p."Preferences" -> 'mascot', '{{}}'::jsonb)) ELSE p."Preferences" - 'theme' - 'background' END) ||
                (CASE WHEN p."AppearanceInitialized" THEN jsonb_build_object('theme', COALESCE(t."Theme", '{{}}'::jsonb),
                    'background', COALESCE(t."Background", '{{}}'::jsonb))
                    ELSE jsonb_build_object('theme', COALESCE(p."Preferences" -> 'theme', '{{}}'::jsonb),
                    'background', COALESCE(p."Preferences" -> 'background', '{{}}'::jsonb)) END),
                'revision', p."Revision", 'activeThemeId', CASE WHEN {2} THEN p."ActiveThemeId" END,
                'themes', (SELECT COALESCE(jsonb_agg(
            """ + ThemeProjection + """
                    ORDER BY t."CreatedAt", t."Id"), '[]'::jsonb)
                    FROM auth."AppearanceThemes" t WHERE {2} AND t."UserId" = p."UserId"
                    AND (NOT {1} OR t."Id" = p."ActiveThemeId")),
                'hasAvatar', p."Avatar" IS NOT NULL, 'hasMascot', p."Mascot" IS NOT NULL,
                'hasBackground', CASE WHEN p."AppearanceInitialized" THEN t."BackgroundId" IS NOT NULL
                    ELSE p."Background" IS NOT NULL END,
                'avatarVersion', p."AvatarVersion", 'mascotVersion', p."MascotVersion",
                'backgroundVersion', p."BackgroundVersion", 'backgroundId', CASE WHEN {2} THEN t."BackgroundId" END)::text AS "Value"
            FROM auth."UserProfiles" p LEFT JOIN auth."AppearanceThemes" t
                ON t."UserId" = p."UserId" AND t."Id" = p."ActiveThemeId"
            WHERE p."UserId" = {0}
            """, user, impersonating, includePersonalThemes).ToListAsync(ct);
        return Results.Content(rows.SingleOrDefault() ??
            """{"preferences":{},"revision":0,"hasAvatar":false,"hasMascot":false,"hasBackground":false,"avatarVersion":0,"mascotVersion":0,"backgroundVersion":0}""",
            "application/json");
    }

    private static async Task<Guid?> OwnerAsync(HttpContext http, ServiceDbContext db, CancellationToken ct, bool read = false)
    {
        http.Response.Headers["Cache-Control"] = "private, no-store";
        var id = http.GetCurrentUserId();
        if (id is null || (!read && http.IsImpersonating())) return null;
        return await db.Users.AnyAsync(x => x.Id == id.Value && x.IsActive && !x.IsLocked, ct) ? id : null;
    }

    public static bool IsValidPatch(string section, JsonElement patch)
    {
        if (!Sections.TryGetValue(section, out var keys) || patch.ValueKind != JsonValueKind.Object ||
            patch.GetRawText().Length > 32_768) return false;
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var property in patch.EnumerateObject())
        {
            if (!keys.Contains(property.Name, StringComparer.Ordinal) || !seen.Add(property.Name)) return false;
            if (property.Value.ValueKind == JsonValueKind.Null) continue;
            if (property.Name is "automatic" or "visible" or "sidebarCollapsed" or "glassEnabled")
            {
                if (property.Value.ValueKind is not (JsonValueKind.True or JsonValueKind.False)) return false;
            }
            else if (property.Name is "liquidBlur" or "overlayOpacity" or "splitRatio" or "glassOpacity")
            {
                if (property.Value.ValueKind != JsonValueKind.Number || !property.Value.TryGetDouble(out var number) ||
                    !double.IsFinite(number) || number < 0 ||
                    number > (property.Name == "overlayOpacity" ? 0.95 : property.Name == "liquidBlur" ? 48 : 100)) return false;
            }
            else if (property.Name is "textColors" or "position" or "preferences")
            {
                if (property.Value.ValueKind != JsonValueKind.Object) return false;
            }
            else if (property.Name is "accessories" or "shortcuts")
            {
                if (property.Value.ValueKind != JsonValueKind.Array) return false;
            }
            else if (property.Value.ValueKind != JsonValueKind.String || property.Value.GetString()!.Length > 250)
                return false;
        }
        return seen.Count > 0;
    }

    private static string? ImageColumn(string kind) => kind switch
    {
        "avatar" => "\"Avatar\"", "mascot" => "\"Mascot\"", "background" => "\"Background\"", _ => null
    };

    private static string ImageVersionColumn(string kind) => kind switch
    {
        "avatar" => "\"AvatarVersion\"", "mascot" => "\"MascotVersion\"", "background" => "\"BackgroundVersion\"",
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };

    public static string? DetectImageType(ReadOnlySpan<byte> data)
    {
        if (data.Length >= 24 && data[..8].SequenceEqual(new byte[] {137,80,78,71,13,10,26,10})
            && data.Slice(12, 4).SequenceEqual("IHDR"u8)) return "image/png";
        if (data.Length >= 4 && data[0] == 0xff && data[1] == 0xd8 && data[2] == 0xff) return "image/jpeg";
        if (data.Length >= 16 && data[..4].SequenceEqual("RIFF"u8) &&
            data.Slice(8, 4).SequenceEqual("WEBP"u8)) return "image/webp";
        return null;
    }

    private static async Task MutateAsync(ServiceDbContext db, Guid user,
        Func<Task<int>> mutate, CancellationToken ct)
    {
        var strategy = db.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();
            await using var transaction = await db.Database.BeginTransactionAsync(ct);
            var changed = await mutate();
            if (changed == 0) return;
            var id = Guid.NewGuid();
            db.OutboxMessages.Add(new OutboxMessage
            {
                EventId = id, EventType = ProfileChangedEvent, EventName = ProfileChangedEvent,
                SourceService = "DholeAuthService",
                PayloadJson = SerializeProfileChanged(user, id),
                CorrelationId = id.ToString("D"), Status = OutboxMessageStatus.Pending,
                RetryCount = 0, CreatedAtUtc = DateTime.UtcNow
            });
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        });
    }
}
