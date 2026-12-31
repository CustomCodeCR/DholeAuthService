using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using Dhole.Auth.Api.Endpoints;
using Dhole.Auth.Domain.Users.Entities;
using Dhole.Auth.Domain.Users.Enums;
using Dhole.Auth.Persistence.DbContexts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Npgsql;

namespace Dhole.Auth.IntegrationTests;

[TestClass]
public sealed class PersonalAppearanceTests
{
    private static readonly string[] ProfileScopes =
        ["dhole.auth.profile.view", "dhole.auth.profile.preferences.edit", "dhole.auth.profile.images.view",
         "dhole.auth.profile.images.edit", "dhole.auth.profile.images.delete"];
    private const string Profile = "/api/auth/profile/me";
    private const string Themes = Profile + "/themes";
    private static readonly byte[] Jpeg = [255, 216, 255, 217];
    private static readonly byte[] Webp = [82, 73, 70, 70, 8, 0, 0, 0, 87, 69, 66, 80, 86, 80, 56, 32];

    [TestMethod]
    public async Task Private_themes_migrate_and_behave_correctly_in_owner_and_impersonated_sessions()
    {
        var connection = Environment.GetEnvironmentVariable("AUTH_IDENTITY_TEST_POSTGRES");
        if (string.IsNullOrWhiteSpace(connection))
            Assert.Inconclusive("Requires the dedicated PostgreSQL integration database.");

        var database = new NpgsqlConnectionStringBuilder(connection) { Database = "appearance_" + Guid.NewGuid().ToString("N") };
        var options = new DbContextOptionsBuilder<ServiceDbContext>().UseNpgsql(database.ConnectionString).Options;
        await using var db = new ServiceDbContext(options);
        try
        {
            await db.Database.MigrateAsync("20261207140100_BindSessionSystem");
            var a = User.Create("alice", "alice@example.test", "Alice", UserType.Internal, "test", null);
            var b = User.Create("bob", "bob@example.test", "Bob", UserType.Internal, "test", null);
            db.Users.AddRange(a, b);
            await db.SaveChangesAsync();
            await db.Database.ExecuteSqlRawAsync("""
                INSERT INTO auth."UserProfiles" ("UserId", "Preferences", "Background")
                VALUES ({0}, '{{"theme":{{"mode":"dark","primaryColor":"#007759","textColors":{{"light":"#12382d"}}}},"background":{{"overlayOpacity":0.4}}}}'::jsonb, {1})
                """, [a.Id, Jpeg], CancellationToken.None);
            await db.Database.MigrateAsync();
            await db.Database.MigrateAsync();

            var builder = WebApplication.CreateBuilder();
            builder.WebHost.UseUrls("http://127.0.0.1:0");
            builder.Services.AddDbContext<ServiceDbContext>(opt => opt.UseNpgsql(database.ConnectionString));
            builder.Services.AddAuthentication("AppearanceTest").AddScheme<AuthenticationSchemeOptions, TestIdentity>("AppearanceTest", null);
            builder.Services.AddAuthorization(options =>
            {
                foreach (var scope in ProfileScopes)
                    options.AddPolicy("Scope:" + scope, policy => policy.RequireClaim("scope", scope));
            });
            await using var app = builder.Build();
            app.MapUserProfileEndpoints();
            await app.StartAsync();
            using var alice = Client(app, a.Id);
            using var bob = Client(app, b.Id);
            using var viewBob = Client(app, b.Id, a.Id);

            var migrated = await Get(alice, Profile);
            var emerald = migrated.GetProperty("themes")[0];
            Assert.AreEqual("Mi apariencia actual", emerald.GetProperty("name").GetString());
            Assert.AreEqual("dark", migrated.GetProperty("preferences").GetProperty("theme").GetProperty("mode").GetString());
            var legacyAsset = emerald.GetProperty("backgroundId").GetGuid();
            CollectionAssert.AreEqual(Jpeg, await alice.GetByteArrayAsync(Profile + "/images/appearance/" + legacyAsset));
            var local = new { theme = new { primaryColor = "#123456", glassOpacity = 35, textColors = new { light = "#000000", dark = "#a7f3d0" } }, background = new { } };
            await Status(HttpStatusCode.NoContent, alice.PostAsJsonAsync(Themes + "/migrate", local));
            await Status(HttpStatusCode.NoContent, alice.PostAsJsonAsync(Themes + "/migrate", local));
            migrated = await Get(alice, Profile);
            Assert.AreEqual(1, migrated.GetProperty("themes").GetArrayLength());
            Assert.AreEqual("#007759", migrated.GetProperty("themes")[0].GetProperty("theme").GetProperty("primaryColor").GetString());
            var colors = migrated.GetProperty("preferences").GetProperty("theme").GetProperty("textColors");
            Assert.AreEqual("#12382d", colors.GetProperty("light").GetString());
            Assert.AreEqual("#a7f3d0", colors.GetProperty("dark").GetString());

            using var invalid = await bob.PostAsJsonAsync(Themes, new { name = "Unsafe", theme = new { primaryColor = "url(javascript:x)" }, background = new { } });
            Assert.AreEqual(HttpStatusCode.BadRequest, invalid.StatusCode);
            await Status(HttpStatusCode.BadRequest, bob.PostAsJsonAsync(Themes, new
            {
                name = "Cross-account reference", theme = new { }, background = new { }, backgroundId = legacyAsset
            }));

            var kuro = await UploadTheme(bob, Webp, "image/webp", activate: true);
            var bobOnly = await CreateTheme(bob, "Personal", "#087E8B");
            var newId = await CreateTheme(alice, "Sakura Zen", "#AD527B");
            var copied = await ResponseJson(alice.PostAsync(Themes + "/" + emerald.GetProperty("id").GetGuid() + "/duplicate", null));
            var duplicateId = copied.GetProperty("id").GetGuid();
            var duplicate = await Get(alice, Themes + "/" + duplicateId);
            Assert.AreEqual(legacyAsset, duplicate.GetProperty("backgroundId").GetGuid());

            var versions = await Task.WhenAll(
                alice.PutAsJsonAsync(Themes + "/" + newId, new { name = "Sakura A", theme = new { }, background = new { }, version = 1 }),
                alice.PutAsJsonAsync(Themes + "/" + newId, new { name = "Sakura B", theme = new { }, background = new { }, version = 1 }));
            using var first = versions[0];
            using var second = versions[1];
            CollectionAssert.AreEquivalent(new[] { HttpStatusCode.NoContent, HttpStatusCode.Conflict }, versions.Select(r => r.StatusCode).ToArray());
            Assert.AreEqual("Mi apariencia actual", (await Get(alice, Profile)).GetProperty("themes")[0].GetProperty("name").GetString());
            await Status(HttpStatusCode.NotFound, bob.GetAsync(Themes + "/" + duplicateId));
            await Status(HttpStatusCode.NotFound, bob.GetAsync(Profile + "/images/appearance/" + legacyAsset));
            await Status(HttpStatusCode.NotFound, viewBob.GetAsync(Themes + "/" + bobOnly));

            var seen = await Get(viewBob, Profile);
            Assert.AreEqual(kuro, seen.GetProperty("activeThemeId").GetGuid());
            Assert.AreEqual(1, seen.GetProperty("themes").GetArrayLength());
            var kuroAsset = seen.GetProperty("backgroundId").GetGuid();
            CollectionAssert.AreEqual(Webp, await viewBob.GetByteArrayAsync(Profile + "/images/appearance/" + kuroAsset));
            await Status(HttpStatusCode.Forbidden, viewBob.PutAsync(Themes + "/" + bobOnly + "/active", null));
            await Status(HttpStatusCode.Forbidden, viewBob.DeleteAsync(Themes + "/" + kuro + "?version=1"));
            await Status(HttpStatusCode.Forbidden, viewBob.PostAsJsonAsync(Themes, new { name = "Blocked", theme = new { }, background = new { } }));
            await Status(HttpStatusCode.Forbidden, viewBob.PostAsJsonAsync(Themes + "/migrate", local));
            await Status(HttpStatusCode.Forbidden, viewBob.PostAsync(Themes + "/" + kuro + "/duplicate", null));
            await Status(HttpStatusCode.Forbidden, viewBob.DeleteAsync(Themes + "/active"));
            await Status(HttpStatusCode.Forbidden, viewBob.PutAsJsonAsync(Profile + "/preferences/theme", new { mode = "light" }));
            Assert.AreEqual(kuro, (await Get(bob, Profile)).GetProperty("activeThemeId").GetGuid());
            Assert.AreEqual(emerald.GetProperty("id").GetGuid(), (await Get(alice, Profile)).GetProperty("activeThemeId").GetGuid());

            await Status(HttpStatusCode.NoContent, alice.PutAsync(Themes + "/" + duplicateId + "/active", null));
            await Status(HttpStatusCode.NoContent, alice.DeleteAsync(Themes + "/" + duplicateId + "?version=1"));
            var fallback = (await Get(alice, Profile)).GetProperty("activeThemeId").GetGuid();
            Assert.AreNotEqual(duplicateId, fallback);
            CollectionAssert.AreEqual(Jpeg, await alice.GetByteArrayAsync(Profile + "/images/appearance/" + legacyAsset));
            await Status(HttpStatusCode.NoContent, alice.DeleteAsync(Themes + "/active"));
            Assert.AreEqual(JsonValueKind.Null, (await Get(alice, Profile)).GetProperty("activeThemeId").ValueKind);
            await Status(HttpStatusCode.NoContent, bob.DeleteAsync(Themes + "/" + bobOnly + "?version=1"));
        }
        finally
        {
            await db.Database.EnsureDeletedAsync();
        }
    }

    private static HttpClient Client(WebApplication app, Guid user, Guid? actor = null)
    {
        var client = new HttpClient { BaseAddress = new Uri(app.Urls.Single()) };
        client.DefaultRequestHeaders.Add("X-Test-User", user.ToString());
        if (actor.HasValue) client.DefaultRequestHeaders.Add("X-Test-Actor", actor.ToString());
        return client;
    }

    private static Task<JsonElement> Get(HttpClient client, string path) => ResponseJson(client.GetAsync(path));

    private static async Task<JsonElement> ResponseJson(Task<HttpResponseMessage> pending)
    {
        using var response = await pending;
        Assert.IsTrue(response.IsSuccessStatusCode, $"{response.StatusCode} {await response.Content.ReadAsStringAsync()}");
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }

    private static async Task Status(HttpStatusCode expected, Task<HttpResponseMessage> pending)
    {
        using var response = await pending;
        Assert.AreEqual(expected, response.StatusCode, await response.Content.ReadAsStringAsync());
    }

    private static async Task<Guid> CreateTheme(HttpClient client, string name, string color)
    {
        var created = await ResponseJson(client.PostAsJsonAsync(Themes, new
        {
            name, theme = new { primaryColor = color }, background = new { }
        }));
        return created.GetProperty("id").GetGuid();
    }

    private static async Task<Guid> UploadTheme(HttpClient client, byte[] bytes, string mime, bool activate)
    {
        using var form = new MultipartFormDataContent();
        form.Add(JsonContent.Create(new { name = "Kuro Samurai", theme = new { primaryColor = "#9F263C", liquidBlur = 16 },
            background = new { overlayOpacity = 0.45 }, activate }), "theme");
        var image = new ByteArrayContent(bytes);
        image.Headers.ContentType = new(mime);
        form.Add(image, "image", "wallpaper");
        return (await ResponseJson(client.PostAsync(Themes, form))).GetProperty("id").GetGuid();
    }

    private sealed class TestIdentity(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger,
        System.Text.Encodings.Web.UrlEncoder encoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.TryGetValue("X-Test-User", out var user)) return Task.FromResult(AuthenticateResult.NoResult());
            var claims = new List<Claim> { new("sub", user.ToString()) };
            if (Request.Headers.TryGetValue("X-Test-Actor", out var actor)) claims.Add(new("impersonator_user_id", actor.ToString()));
            foreach (var scope in ProfileScopes)
                claims.Add(new("scope", scope));
            var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, Scheme.Name));
            return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(principal, Scheme.Name)));
        }
    }
}
