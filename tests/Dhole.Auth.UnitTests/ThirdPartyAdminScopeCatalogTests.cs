using System.Reflection;
using System.Collections;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class ThirdPartyAdminScopeCatalogTests
{
    [TestMethod]
    public void LegacyManagerMigratesOnlyToTheFifteenAdministrativeScopes()
    {
        var assembly = typeof(DatabaseSeeder).Assembly;
        var migration = assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var scopes = grants["integrations.thirdparty.manage"];
        var catalog = assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var codes = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).ToArray();
        foreach (var scope in scopes) Assert.AreEqual(1, codes.Count(x => x == scope), scope);
        Assert.AreEqual(15, scopes.Length);
        CollectionAssert.AreEquivalent(new string[] {
            "dhole.gateway.third-party.status.view",
            "dhole.gateway.third-party.catalog.view",
            "dhole.gateway.third-party.services.view",
            "dhole.gateway.third-party.routes.discover",
            "dhole.gateway.third-party.routes.resolve",
            "dhole.gateway.third-party.endpoints.view",
            "dhole.gateway.third-party.endpoints.create",
            "dhole.gateway.third-party.endpoints.edit",
            "dhole.gateway.third-party.endpoint-keys.view",
            "dhole.gateway.third-party.endpoint-keys.create",
            "dhole.gateway.third-party.keys.view",
            "dhole.gateway.third-party.keys.create",
            "dhole.gateway.third-party.keys.assign-endpoints",
            "dhole.gateway.third-party.keys.revoke",
            "dhole.gateway.third-party.preview.execute",
        }, scopes);
    }
}
