using System.Text.Json;
using CustomCodeFramework.Messaging.Outbox;
using Dhole.Auth.Api.Extensions;
using Dhole.Auth.Api.Authorization;
using Dhole.Auth.Persistence.DbContexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Dhole.Auth.Api.Endpoints;

/// <summary>Private, owner-only appearance and UI preferences. Identity and credentials remain in Users.</summary>
public static class UserProfileEndpoints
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
            var user = await OwnerAsync(http, db, ct);
            if (user is null) return Results.Forbid();
            return await ReadProfileAsync(db, user.Value, ct);
        }).RequireScope(GranularIdentityScopeNames.ProfileMeView);

        group.MapPut("/preferences/{section}", async (string section, JsonElement patch,
            HttpContext http, ServiceDbContext db, IConfiguration config, CancellationToken ct) =>
        {
            var user = await OwnerAsync(http, db, ct);
            if (user is null) return Results.Forbid();
            if (!IsValidPatch(section, patch)) return Results.BadRequest(new { code = "AUTH_PROFILE_INVALID_PREFERENCES" });
            var json = patch.GetRawText();
            await MutateAsync(db, config, user.Value, async () =>
                await db.Database.ExecuteSqlRawAsync("""
                    INSERT INTO auth."UserProfiles" AS p ("UserId", "Preferences")
                    VALUES ({0}, jsonb_build_object(CAST({1} AS text), CAST({2} AS jsonb)))
                    ON CONFLICT ("UserId") DO UPDATE SET
                        "Preferences" = jsonb_set(p."Preferences", ARRAY[CAST({1} AS text)],
                            COALESCE(p."Preferences" -> CAST({1} AS text), '{{}}'::jsonb) || CAST({2} AS jsonb), true),
                        "Revision" = p."Revision" + 1, "UpdatedAtUtc" = now()
                    WHERE p."Preferences" -> CAST({1} AS text) IS DISTINCT FROM
                        COALESCE(p."Preferences" -> CAST({1} AS text), '{{}}'::jsonb) || CAST({2} AS jsonb)
                    """, new object[] { user.Value, section, json }, ct), ct);
            return Results.NoContent();
        }).RequireScope(GranularIdentityScopeNames.ProfilePreferencesEdit).WithMetadata(new RequestSizeLimitAttribute(128 * 1024));

        group.MapGet("/images/{kind}", async (string kind, HttpContext http,
            ServiceDbContext db, CancellationToken ct) =>
        {
            var user = await OwnerAsync(http, db, ct);
            if (user is null) return Results.Forbid();
            var column = ImageColumn(kind);
            if (column is null) return Results.NotFound();
            // Column is from the closed mapping below, never from request input.
            var rows = await db.Database.SqlQueryRaw<byte[]>(
                "SELECT " + column + " AS \"Value\" FROM auth.\"UserProfiles\" WHERE \"UserId\" = {0} AND " + column + " IS NOT NULL",
                user.Value).ToListAsync(ct);
            var data = rows.SingleOrDefault();
            var type = data is null ? null : DetectImageType(data);
            if (data is null || type is null) return Results.NotFound();
            http.Response.Headers["X-Content-Type-Options"] = "nosniff";
            return Results.File(data, type);
        }).RequireScope(GranularIdentityScopeNames.ProfileImagesView);

        group.MapPut("/images/{kind}", async (string kind, HttpContext http,
            ServiceDbContext db, IConfiguration config, CancellationToken ct) =>
        {
            var user = await OwnerAsync(http, db, ct);
            if (user is null) return Results.Forbid();
            var column = ImageColumn(kind);
            if (column is null) return Results.NotFound();
            var max = kind == "background" ? BackgroundLimit : ImageLimit;
            if (http.Request.ContentLength > max) return Results.StatusCode(413);
            using var image = new MemoryStream();
            var buffer = new byte[81920];
            int count;
            while ((count = await http.Request.Body.ReadAsync(buffer.AsMemory(), ct)) != 0)
            {
                if (image.Length + count > max) return Results.StatusCode(413);
                image.Write(buffer, 0, count);
            }
            var data = image.ToArray();
            var type = DetectImageType(data);
            if (type is null || !string.Equals(type, http.Request.ContentType, StringComparison.OrdinalIgnoreCase))
                return Results.BadRequest(new { code = "AUTH_PROFILE_INVALID_IMAGE" });
            var versionColumn = ImageVersionColumn(kind);
            await MutateAsync(db, config, user.Value, async () =>
                await db.Database.ExecuteSqlRawAsync(
                    "INSERT INTO auth.\"UserProfiles\" AS p (\"UserId\", " + column + ", " + versionColumn + ") VALUES ({0}, {1}, 1) " +
                    "ON CONFLICT (\"UserId\") DO UPDATE SET " + column + " = EXCLUDED." + column +
                    ", " + versionColumn + " = p." + versionColumn + " + 1, \"Revision\" = p.\"Revision\" + 1, \"UpdatedAtUtc\" = now() WHERE p." + column +
                    " IS DISTINCT FROM EXCLUDED." + column, new object[] { user.Value, data }, ct), ct);
            return Results.NoContent();
        }).RequireScope(GranularIdentityScopeNames.ProfileImagesEdit).WithMetadata(new RequestSizeLimitAttribute(BackgroundLimit));

        group.MapDelete("/images/{kind}", async (string kind, HttpContext http,
            ServiceDbContext db, IConfiguration config, CancellationToken ct) =>
        {
            var user = await OwnerAsync(http, db, ct);
            if (user is null) return Results.Forbid();
            var column = ImageColumn(kind);
            if (column is null) return Results.NotFound();
            var versionColumn = ImageVersionColumn(kind);
            await MutateAsync(db, config, user.Value, async () =>
                await db.Database.ExecuteSqlRawAsync(
                    "UPDATE auth.\"UserProfiles\" SET " + column + " = NULL, " + versionColumn + " = " + versionColumn + " + 1, \"Revision\" = \"Revision\" + 1, " +
                    "\"UpdatedAtUtc\" = now() WHERE \"UserId\" = {0} AND " + column + " IS NOT NULL",
                    new object[] { user.Value }, ct), ct);
            return Results.NoContent();
        }).RequireScope(GranularIdentityScopeNames.ProfileImagesDelete);
        return app;
    }

    // Shared projection: preferences and image-presence metadata only, never image bytes.
    internal static async Task<IResult> ReadProfileAsync(ServiceDbContext db, Guid user, CancellationToken ct)
    {
        var rows = await db.Database.SqlQueryRaw<string>("""
            SELECT jsonb_build_object('preferences', "Preferences", 'revision', "Revision",
                'hasAvatar', "Avatar" IS NOT NULL, 'hasMascot', "Mascot" IS NOT NULL,
                'hasBackground', "Background" IS NOT NULL,
                'avatarVersion', "AvatarVersion", 'mascotVersion', "MascotVersion",
                'backgroundVersion', "BackgroundVersion")::text AS "Value"
            FROM auth."UserProfiles" WHERE "UserId" = {0}
            """, user).ToListAsync(ct);
        return Results.Content(rows.SingleOrDefault() ??
            """{"preferences":{},"revision":0,"hasAvatar":false,"hasMascot":false,"hasBackground":false,"avatarVersion":0,"mascotVersion":0,"backgroundVersion":0}""",
            "application/json");
    }

    private static async Task<Guid?> OwnerAsync(HttpContext http, ServiceDbContext db, CancellationToken ct)
    {
        http.Response.Headers["Cache-Control"] = "private, no-store";
        var id = http.GetCurrentUserId();
        if (id is null || http.IsImpersonating()) return null;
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

    private static async Task MutateAsync(ServiceDbContext db, IConfiguration config, Guid user,
        Func<Task<int>> mutate, CancellationToken ct)
    {
        var strategy = db.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();
            await using var transaction = await db.Database.BeginTransactionAsync(ct);
            var changed = await mutate();
            if (changed > 0)
            {
                var id = Guid.NewGuid();
                var at = DateTimeOffset.UtcNow;
                db.OutboxMessages.Add(new OutboxMessage
                {
                    EventId = id, EventType = ProfileChangedEvent, EventName = ProfileChangedEvent,
                    SourceService = "DholeAuthService",
                    PayloadJson = SerializeProfileChanged(user, id),
                    CorrelationId = id.ToString("D"), Status = OutboxMessageStatus.Pending,
                    RetryCount = 0, CreatedAtUtc = at.UtcDateTime
                });
                await db.SaveChangesAsync(ct);
            }
            await transaction.CommitAsync(ct);
        });
    }
}
