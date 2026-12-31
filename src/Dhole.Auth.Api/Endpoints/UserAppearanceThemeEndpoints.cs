using System.Text.Json;
using System.Text.RegularExpressions;
using Dhole.Auth.Api.Authorization;
using Dhole.Auth.Api.Extensions;
using Dhole.Auth.Persistence.DbContexts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Dhole.Auth.Api.Endpoints;

public static partial class UserProfileEndpoints
{
    public sealed record ThemeInput(string? Name, JsonElement Theme, JsonElement Background,
        Guid? BackgroundId, long? Version, bool Activate = false);

    private const int ThumbnailLimit = 256 * 1024;
    private const string ThemeProjection = """
        jsonb_build_object('id', t."Id", 'name', t."Name", 'theme', t."Theme", 'background', t."Background",
            'backgroundId', t."BackgroundId", 'createdAt', t."CreatedAt", 'updatedAt', t."UpdatedAt",
            'version', t."Version", 'active', t."Id" IS NOT DISTINCT FROM p."ActiveThemeId")
        """;
    private static readonly JsonSerializerOptions ThemeJson = new(JsonSerializerDefaults.Web)
    {
        UnmappedMemberHandling = System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow
    };

    private static void MapAppearanceThemes(RouteGroupBuilder profile)
    {
        var themes = profile.MapGroup("/themes");

        themes.MapGet("", (HttpContext http, ServiceDbContext db, CancellationToken ct) =>
            ReadThemesAsync(http, db, null, ct)).RequireScope(GranularIdentityScopeNames.ProfileMeView);
        themes.MapGet("/{id:guid}", (Guid id, HttpContext http, ServiceDbContext db, CancellationToken ct) =>
            ReadThemesAsync(http, db, id, ct)).RequireScope(GranularIdentityScopeNames.ProfileMeView);
        profile.MapGet("/images/appearance/{id:guid}", async (Guid id, bool? thumbnail, HttpContext http, ServiceDbContext db, CancellationToken ct) =>
        {
            var user = await OwnerAsync(http, db, ct, read: true);
            return user is null ? Results.Forbid() : await ReadBackgroundAsync(db, http, user.Value, id, ct, thumbnail == true);
        }).RequireScope(GranularIdentityScopeNames.ProfileImagesView);

        themes.MapPost("", (HttpContext http, ServiceDbContext db, IAuthorizationService auth, CancellationToken ct) =>
            SaveThemeAsync(http, db, auth, null, ct)).RequireScope(GranularIdentityScopeNames.ProfilePreferencesEdit)
            .WithMetadata(new RequestSizeLimitAttribute(BackgroundLimit + ThumbnailLimit + 128 * 1024));
        themes.MapPut("/{id:guid}", (Guid id, HttpContext http, ServiceDbContext db, IAuthorizationService auth, CancellationToken ct) =>
            SaveThemeAsync(http, db, auth, id, ct)).RequireScope(GranularIdentityScopeNames.ProfilePreferencesEdit)
            .WithMetadata(new RequestSizeLimitAttribute(BackgroundLimit + ThumbnailLimit + 128 * 1024));

        themes.MapPost("/migrate", async (ThemeInput input, HttpContext http, ServiceDbContext db, CancellationToken ct) =>
        {
            var user = await OwnerAsync(http, db, ct);
            if (user is null) return Results.Forbid();
            var migration = input with { Name = "Mi apariencia actual" };
            if (input.BackgroundId.HasValue || !IsValidTheme(migration)) return Results.BadRequest();
            if (!input.Theme.EnumerateObject().Any() && !input.Background.EnumerateObject().Any()) return Results.NoContent();
            await MutateAppearanceAsync(db, user.Value, async () =>
            {
                var id = Guid.NewGuid();
                var inserted = await db.Database.ExecuteSqlRawAsync("""
                    WITH legacy AS (
                        SELECT "Preferences", CASE WHEN "Background" IS NOT NULL THEN gen_random_uuid() END AS asset, "Background"
                        FROM auth."UserProfiles" WHERE "UserId" = {0} AND NOT "AppearanceInitialized"
                    ), image AS (
                        INSERT INTO auth."AppearanceBackgrounds" ("UserId", "Id", "Data")
                        SELECT {0}, asset, "Background" FROM legacy WHERE asset IS NOT NULL RETURNING "Id"
                    )
                    INSERT INTO auth."AppearanceThemes" ("UserId", "Id", "Name", "Theme", "Background", "BackgroundId", "LegacyOrigin")
                    SELECT {0}, {1}, 'Mi apariencia actual',
                        CAST({2} AS jsonb) || COALESCE(NULLIF("Preferences" -> 'theme', 'null'::jsonb), '{{}}'::jsonb),
                        CAST({3} AS jsonb) || COALESCE(NULLIF("Preferences" -> 'background', 'null'::jsonb), '{{}}'::jsonb), image."Id", true
                    FROM legacy LEFT JOIN image ON image."Id" = legacy.asset
                    """, [user.Value, id, input.Theme.GetRawText(), input.Background.GetRawText()], ct);
                if (inserted > 0) return await SetActiveThemeAsync(db, user.Value, id, ct);
                // Fill missing values only in the original migrated theme. Explicitly edited themes are authoritative.
                return await db.Database.ExecuteSqlRawAsync("""
                    WITH merged AS (
                        SELECT t."Id", CAST({1} AS jsonb) || t."Theme" ||
                            CASE WHEN jsonb_typeof(t."Theme" -> 'textColors') = 'object'
                                AND jsonb_typeof(CAST({1} AS jsonb) -> 'textColors') = 'object'
                            THEN jsonb_build_object('textColors',
                                (CAST({1} AS jsonb) -> 'textColors') || (t."Theme" -> 'textColors'))
                            ELSE '{{}}'::jsonb END AS theme,
                            CAST({2} AS jsonb) || t."Background" AS background
                        FROM auth."UserProfiles" p JOIN auth."AppearanceThemes" t USING ("UserId")
                        WHERE t."UserId" = {0} AND p."ActiveThemeId" = t."Id" AND t."LegacyOrigin" AND t."Version" = 1
                    )
                    UPDATE auth."AppearanceThemes" t SET "Theme" = m.theme, "Background" = m.background,
                        "Version" = t."Version" + 1, "UpdatedAt" = now()
                    FROM merged m WHERE t."UserId" = {0} AND t."Id" = m."Id"
                        AND (t."Theme" IS DISTINCT FROM m.theme OR t."Background" IS DISTINCT FROM m.background)
                    """, [user.Value, input.Theme.GetRawText(), input.Background.GetRawText()], ct);
            }, ct);
            return Results.NoContent();
        }).RequireScope(GranularIdentityScopeNames.ProfilePreferencesEdit)
            .WithMetadata(new RequestSizeLimitAttribute(64 * 1024));

        themes.MapPost("/{id:guid}/duplicate", async (Guid id, HttpContext http, ServiceDbContext db, CancellationToken ct) =>
        {
            var user = await OwnerAsync(http, db, ct);
            if (user is null) return Results.Forbid();
            var duplicate = Guid.NewGuid();
            var count = 0;
            await MutateAppearanceAsync(db, user.Value, async () => count = await db.Database.ExecuteSqlRawAsync("""
                INSERT INTO auth."AppearanceThemes" ("UserId", "Id", "Name", "Theme", "Background", "BackgroundId")
                SELECT "UserId", {2}, left("Name", 112) || ' (copia)', "Theme", "Background", "BackgroundId"
                FROM auth."AppearanceThemes" WHERE "UserId" = {0} AND "Id" = {1}
                """, [user.Value, id, duplicate], ct), ct);
            return count == 0 ? Results.NotFound() : Results.Created($"/api/auth/profile/me/themes/{duplicate}", new { id = duplicate });
        }).RequireScope(GranularIdentityScopeNames.ProfilePreferencesEdit);

        themes.MapPut("/{id:guid}/active", (Guid id, HttpContext http, ServiceDbContext db, CancellationToken ct) =>
            ActivateThemeAsync(http, db, id, ct)).RequireScope(GranularIdentityScopeNames.ProfilePreferencesEdit);
        themes.MapDelete("/active", (HttpContext http, ServiceDbContext db, CancellationToken ct) =>
            ActivateThemeAsync(http, db, null, ct)).RequireScope(GranularIdentityScopeNames.ProfilePreferencesEdit);

        themes.MapDelete("/{id:guid}", async (Guid id, long version, HttpContext http, ServiceDbContext db, CancellationToken ct) =>
        {
            var user = await OwnerAsync(http, db, ct);
            if (user is null) return Results.Forbid();
            IResult result = Results.NotFound();
            await MutateAppearanceAsync(db, user.Value, async () =>
            {
                var existing = await ReadThemeVersionAsync(db, user.Value, id, ct);
                if (existing == 0) return 0;
                if (existing != version)
                {
                    result = Results.Conflict(new { code = "AUTH_PROFILE_THEME_CHANGED" });
                    return 0;
                }
                await db.Database.ExecuteSqlRawAsync("""
                    UPDATE auth."UserProfiles" p SET "ActiveThemeId" = (
                        SELECT "Id" FROM auth."AppearanceThemes" WHERE "UserId" = {0} AND "Id" <> {1}
                        ORDER BY "UpdatedAt" DESC, "Id" LIMIT 1)
                    WHERE p."UserId" = {0} AND p."ActiveThemeId" = {1}
                    """, [user.Value, id], ct);
                var count = await db.Database.ExecuteSqlRawAsync("""
                    DELETE FROM auth."AppearanceThemes" WHERE "UserId" = {0} AND "Id" = {1}
                    """, [user.Value, id], ct);
                result = Results.NoContent();
                return count;
            }, ct);
            return result;
        }).RequireScope(GranularIdentityScopeNames.ProfilePreferencesEdit);
    }

    private static async Task<IResult> ReadThemesAsync(HttpContext http, ServiceDbContext db, Guid? id, CancellationToken ct)
    {
        var user = await OwnerAsync(http, db, ct, read: true);
        if (user is null) return Results.Forbid();
        var rows = await db.Database.SqlQueryRaw<string>("SELECT " + ThemeProjection + """
            ::text AS "Value"
            FROM auth."AppearanceThemes" t JOIN auth."UserProfiles" p USING ("UserId")
            WHERE t."UserId" = {0} AND (NOT {1} OR t."Id" = p."ActiveThemeId")
                AND (t."Id" = {2} OR {3})
            ORDER BY t."CreatedAt", t."Id"
            """, user.Value, http.IsImpersonating(), id ?? Guid.Empty, id is null).ToListAsync(ct);
        if (id is null) return Results.Content("[" + string.Join(',', rows) + "]", "application/json");
        return rows.Count == 0 ? Results.NotFound() : Results.Content(rows[0], "application/json");
    }

    private static async Task<IResult> SaveThemeAsync(HttpContext http, ServiceDbContext db, IAuthorizationService auth,
        Guid? id, CancellationToken ct)
    {
        var user = await OwnerAsync(http, db, ct);
        if (user is null) return Results.Forbid();
        if (http.Request.ContentLength > BackgroundLimit + ThumbnailLimit + 128 * 1024) return Results.StatusCode(413);

        ThemeInput? input;
        IFormFile? file = null;
        IFormFile? thumbnailFile = null;
        try
        {
            if (http.Request.HasFormContentType)
            {
                var form = await http.Request.ReadFormAsync(ct);
                if (form.Count != 1 || form.Files.Count is < 1 or > 2 || !form.TryGetValue("theme", out var json) ||
                    json.Count != 1 || json.ToString().Length > 64 * 1024)
                    return Results.BadRequest();
                input = JsonSerializer.Deserialize<ThemeInput>(json.ToString(), ThemeJson);
                file = form.Files.GetFile("image");
                thumbnailFile = form.Files.GetFile("thumbnail");
                if (file is null || (form.Files.Count == 2 && thumbnailFile is null)) return Results.BadRequest();
            }
            else
            {
                var bytes = await ReadImageAsync(http.Request.Body, 64 * 1024, ct);
                if (bytes is null) return Results.StatusCode(413);
                input = JsonSerializer.Deserialize<ThemeInput>(bytes, ThemeJson);
            }
        }
        catch (Exception error) when (error is JsonException or InvalidDataException or BadHttpRequestException)
        {
            return Results.BadRequest(new { code = "AUTH_PROFILE_INVALID_THEME" });
        }
        if (input is null || !IsValidTheme(input) || (id.HasValue && input.Version is not > 0) ||
            (file is not null && input.BackgroundId.HasValue))
            return Results.BadRequest(new { code = "AUTH_PROFILE_INVALID_THEME" });

        byte[]? data = null;
        byte[]? thumbnail = null;
        if (file is not null)
        {
            if (!(await auth.AuthorizeAsync(http.User, "Scope:" + GranularIdentityScopeNames.ProfileImagesEdit)).Succeeded)
                return Results.Forbid();
            if (file.Length > BackgroundLimit) return Results.StatusCode(413);
            await using var stream = file.OpenReadStream();
            data = await ReadImageAsync(stream, BackgroundLimit, ct);
            if (data is null) return Results.StatusCode(413);
            if (!IsValidImage(data, file.ContentType)) return Results.BadRequest(new { code = "AUTH_PROFILE_INVALID_IMAGE" });
            if (thumbnailFile is not null)
            {
                if (thumbnailFile.Length > ThumbnailLimit) return Results.StatusCode(413);
                await using var thumbnailStream = thumbnailFile.OpenReadStream();
                thumbnail = await ReadImageAsync(thumbnailStream, ThumbnailLimit, ct);
                if (thumbnail is null) return Results.StatusCode(413);
                if (!IsValidImage(thumbnail, thumbnailFile.ContentType))
                    return Results.BadRequest(new { code = "AUTH_PROFILE_INVALID_IMAGE" });
            }
        }

        var themeId = id ?? Guid.NewGuid();
        var backgroundId = data is not null ? Guid.NewGuid() : input.BackgroundId;
        IResult result = Results.NoContent();
        await MutateAppearanceAsync(db, user.Value, async () =>
        {
            if (id.HasValue)
            {
                var existing = await ReadThemeVersionAsync(db, user.Value, themeId, ct);
                if (existing == 0) { result = Results.NotFound(); return 0; }
                if (existing != input.Version)
                {
                    result = Results.Conflict(new { code = "AUTH_PROFILE_THEME_CHANGED" });
                    return 0;
                }
            }
            if (input.BackgroundId is Guid reference)
            {
                var owned = await db.Database.SqlQueryRaw<bool>("""
                    SELECT EXISTS (SELECT 1 FROM auth."AppearanceThemes"
                        WHERE "UserId" = {0} AND "BackgroundId" = {1}) AS "Value"
                    """, user.Value, reference).SingleAsync(ct);
                if (!owned) { result = Results.BadRequest(new { code = "AUTH_PROFILE_INVALID_IMAGE" }); return 0; }
            }
            if (data is not null)
                await db.Database.ExecuteSqlRawAsync("""
                    INSERT INTO auth."AppearanceBackgrounds" ("UserId", "Id", "Data", "Thumbnail")
                    VALUES ({0}, {1}, {2}, NULLIF({3}, ''::bytea))
                    """, [user.Value, backgroundId!.Value, data, thumbnail ?? Array.Empty<byte>()], ct);

            // PostgreSQL infers the nullable asset parameter from the explicit uuid conversion.
            var count = await db.Database.ExecuteSqlRawAsync("""
                INSERT INTO auth."AppearanceThemes" AS t ("UserId", "Id", "Name", "Theme", "Background", "BackgroundId")
                VALUES ({0}, {1}, {2}, CAST({3} AS jsonb), CAST({4} AS jsonb), NULLIF({5}, '00000000-0000-0000-0000-000000000000'::uuid))
                ON CONFLICT ("UserId", "Id") DO UPDATE SET "Name" = EXCLUDED."Name", "Theme" = EXCLUDED."Theme",
                    "Background" = EXCLUDED."Background", "BackgroundId" = EXCLUDED."BackgroundId",
                    "UpdatedAt" = now(), "Version" = t."Version" + 1
                """, [user.Value, themeId, input.Name!.Trim(), input.Theme.GetRawText(), input.Background.GetRawText(),
                    backgroundId ?? Guid.Empty], ct);
            if (input.Activate) await SetActiveThemeAsync(db, user.Value, themeId, ct);
            result = id.HasValue ? Results.NoContent() :
                Results.Created($"/api/auth/profile/me/themes/{themeId}", new { id = themeId });
            return count;
        }, ct);
        return result;
    }

    private static async Task<IResult> ActivateThemeAsync(HttpContext http, ServiceDbContext db, Guid? id, CancellationToken ct)
    {
        var user = await OwnerAsync(http, db, ct);
        if (user is null) return Results.Forbid();
        var found = true;
        await MutateAppearanceAsync(db, user.Value, async () =>
        {
            found = id is null || await ReadThemeVersionAsync(db, user.Value, id.Value, ct) > 0;
            return found ? await SetActiveThemeAsync(db, user.Value, id, ct) : 0;
        }, ct);
        return found ? Results.NoContent() : Results.NotFound();
    }

    private static Task<int> SetActiveThemeAsync(ServiceDbContext db, Guid user, Guid? id, CancellationToken ct) =>
        db.Database.ExecuteSqlRawAsync("""
            UPDATE auth."UserProfiles" SET "AppearanceInitialized" = true,
                "ActiveThemeId" = NULLIF({1}, '00000000-0000-0000-0000-000000000000'::uuid)
            WHERE "UserId" = {0} AND (NOT "AppearanceInitialized" OR "ActiveThemeId" IS DISTINCT FROM
                NULLIF({1}, '00000000-0000-0000-0000-000000000000'::uuid))
            """, [user, id ?? Guid.Empty], ct);

    private static Task<long> ReadThemeVersionAsync(ServiceDbContext db, Guid user, Guid id, CancellationToken ct) =>
        db.Database.SqlQueryRaw<long>("""
            SELECT "Version" AS "Value" FROM auth."AppearanceThemes" WHERE "UserId" = {0} AND "Id" = {1}
            """, user, id).SingleOrDefaultAsync(ct);

    private static Task MutateAppearanceAsync(ServiceDbContext db, Guid user, Func<Task<int>> change, CancellationToken ct) =>
        MutateAsync(db, user, async () =>
        {
            await db.Database.ExecuteSqlRawAsync("""
                INSERT INTO auth."UserProfiles" ("UserId") VALUES ({0}) ON CONFLICT ("UserId") DO NOTHING
                """, [user], ct);
            await db.Database.SqlQueryRaw<Guid>("""
                SELECT "UserId" AS "Value" FROM auth."UserProfiles" WHERE "UserId" = {0} FOR UPDATE
                """, user).ToListAsync(ct);
            var count = await change();
            if (count == 0) return 0;
            await db.Database.ExecuteSqlRawAsync("""
                DELETE FROM auth."AppearanceBackgrounds" b WHERE b."UserId" = {0} AND NOT EXISTS (
                    SELECT 1 FROM auth."AppearanceThemes" t WHERE t."UserId" = b."UserId" AND t."BackgroundId" = b."Id");
                UPDATE auth."UserProfiles" SET "Revision" = "Revision" + 1, "UpdatedAtUtc" = now(),
                    "BackgroundVersion" = "BackgroundVersion" + 1 WHERE "UserId" = {0};
                """, [user], ct);
            return count;
        }, ct);

    private static async Task<Guid> LegacyAppearanceTargetAsync(ServiceDbContext db, Guid user, CancellationToken ct)
    {
        var ids = await db.Database.SqlQueryRaw<Guid>("""
            SELECT COALESCE("ActiveThemeId", '00000000-0000-0000-0000-000000000000'::uuid) AS "Value"
            FROM auth."UserProfiles" WHERE "UserId" = {0} AND "AppearanceInitialized"
            """, user).ToListAsync(ct);
        if (ids.Count == 0) return Guid.Empty;
        if (ids[0] != Guid.Empty) return ids[0];
        var id = Guid.NewGuid();
        await db.Database.ExecuteSqlRawAsync("""
            INSERT INTO auth."AppearanceThemes" ("UserId", "Id", "Name", "Theme", "Background")
            VALUES ({0}, {1}, 'Mi apariencia actual', '{{}}'::jsonb, '{{}}'::jsonb)
            """, [user, id], ct);
        await SetActiveThemeAsync(db, user, id, ct);
        return id;
    }

    private static async Task<int> WriteLegacyBackgroundAsync(ServiceDbContext db, Guid user, byte[]? data, CancellationToken ct)
    {
        var id = await LegacyAppearanceTargetAsync(db, user, ct);
        if (id == Guid.Empty)
        {
            return data is null
                ? await db.Database.ExecuteSqlRawAsync("""
                    UPDATE auth."UserProfiles" SET "Background" = NULL WHERE "UserId" = {0} AND "Background" IS NOT NULL
                    """, [user], ct)
                : await db.Database.ExecuteSqlRawAsync("""
                    UPDATE auth."UserProfiles" SET "Background" = {1} WHERE "UserId" = {0} AND "Background" IS DISTINCT FROM {1}
                    """, [user, data], ct);
        }
        var asset = Guid.Empty;
        if (data is not null)
        {
            asset = Guid.NewGuid();
            await db.Database.ExecuteSqlRawAsync("""
                INSERT INTO auth."AppearanceBackgrounds" ("UserId", "Id", "Data") VALUES ({0}, {1}, {2})
                """, [user, asset, data], ct);
        }
        return await db.Database.ExecuteSqlRawAsync("""
            UPDATE auth."AppearanceThemes" SET "BackgroundId" = NULLIF({2}, '00000000-0000-0000-0000-000000000000'::uuid),
                "Version" = "Version" + 1, "UpdatedAt" = now()
            WHERE "UserId" = {0} AND "Id" = {1}
            """, [user, id, asset], ct);
    }

    private static async Task<IResult> ReadBackgroundAsync(ServiceDbContext db, HttpContext http, Guid user, Guid? id, CancellationToken ct, bool thumbnail = false)
    {
        var rows = id is null
            ? await db.Database.SqlQueryRaw<byte[]>("""
                SELECT CASE WHEN p."AppearanceInitialized" THEN b."Data" ELSE p."Background" END AS "Value"
                FROM auth."UserProfiles" p LEFT JOIN auth."AppearanceThemes" t
                    ON t."UserId" = p."UserId" AND t."Id" = p."ActiveThemeId"
                LEFT JOIN auth."AppearanceBackgrounds" b ON b."UserId" = t."UserId" AND b."Id" = t."BackgroundId"
                WHERE p."UserId" = {0} AND CASE WHEN p."AppearanceInitialized" THEN b."Data" IS NOT NULL ELSE p."Background" IS NOT NULL END
                """, user).ToListAsync(ct)
            : await db.Database.SqlQueryRaw<byte[]>("""
                SELECT CASE WHEN {3} THEN COALESCE(b."Thumbnail", b."Data") ELSE b."Data" END AS "Value"
                FROM auth."AppearanceBackgrounds" b
                WHERE b."UserId" = {0} AND b."Id" = {1} AND EXISTS (
                    SELECT 1 FROM auth."AppearanceThemes" t JOIN auth."UserProfiles" p USING ("UserId")
                    WHERE t."UserId" = b."UserId" AND t."BackgroundId" = b."Id"
                        AND (NOT {2} OR t."Id" = p."ActiveThemeId"))
                """, user, id.Value, http.IsImpersonating(), thumbnail).ToListAsync(ct);
        return ImageResult(http, rows.SingleOrDefault());
    }

    private static IResult ImageResult(HttpContext http, byte[]? data)
    {
        var type = data is null ? null : DetectImageType(data);
        if (data is null || type is null) return Results.NotFound();
        http.Response.Headers["X-Content-Type-Options"] = "nosniff";
        return Results.File(data, type);
    }

    private static bool IsValidImage(byte[] data, string? mime) =>
        DetectImageType(data) is string type && string.Equals(type, mime, StringComparison.OrdinalIgnoreCase);

    private static async Task<byte[]?> ReadImageAsync(Stream stream, int max, CancellationToken ct)
    {
        using var data = new MemoryStream();
        var buffer = new byte[81920];
        int count;
        while ((count = await stream.ReadAsync(buffer.AsMemory(), ct)) != 0)
        {
            if (data.Length + count > max) return null;
            data.Write(buffer, 0, count);
        }
        return data.ToArray();
    }

    [GeneratedRegex(@"\A#[0-9a-fA-F]{6}\z")]
    private static partial Regex HexColor();

    public static bool IsValidTheme(ThemeInput input)
    {
        if (input.Name?.Trim() is not { Length: > 0 and <= 120 } || input.Name.Any(char.IsControl) ||
            input.Theme.ValueKind != JsonValueKind.Object || input.Background.ValueKind != JsonValueKind.Object)
            return false;
        if (input.Theme.EnumerateObject().Any() && !IsValidPatch("theme", input.Theme) ||
            input.Background.EnumerateObject().Any() && !IsValidPatch("background", input.Background)) return false;
        if (input.Background.TryGetProperty("fileName", out var fileName) && fileName.ValueKind == JsonValueKind.String &&
            fileName.GetString()!.Any(char.IsControl)) return false;
        if (input.Theme.TryGetProperty("mode", out var mode) && mode.ValueKind != JsonValueKind.Null &&
            mode.GetString() is not ("light" or "dark" or "system")) return false;
        if (input.Theme.TryGetProperty("primaryColor", out var primary) && !ValidColor(primary)) return false;
        if (!input.Theme.TryGetProperty("textColors", out var text) || text.ValueKind == JsonValueKind.Null) return true;
        var colors = text.EnumerateObject().ToArray();
        return colors.Length <= 2 && colors.Select(c => c.Name).Distinct().Count() == colors.Length &&
            colors.All(c => c.Name is "light" or "dark" && ValidColor(c.Value));
    }

    private static bool ValidColor(JsonElement color) => color.ValueKind == JsonValueKind.Null ||
        color.ValueKind == JsonValueKind.String && HexColor().IsMatch(color.GetString()!);
}
