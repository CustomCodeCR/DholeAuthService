using Dhole.Auth.Persistence.Seed;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class ThirdPartyAdminScopeCatalogTests
{
    [TestMethod]
    public void LegacyManagerMigratesOnlyToTheFifteenAdministrativeScopes()
    {
        var scopes = GranularScopeGrantMigration.ExistingGrants["integrations.thirdparty.manage"];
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
