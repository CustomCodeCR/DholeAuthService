using Dhole.Auth.Persistence.Seed;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class DynamicsGranularScopeCatalogTests
{
    [TestMethod]
    public void Granular_dynamics_grants_preserve_previous_role_boundary()
    {
        var normal = new[] { "dhole.dynamics.connections.view", "dhole.dynamics.connections.upsert", "dhole.dynamics.connections.rotate-secret", "dhole.dynamics.connections.test", "dhole.dynamics.legacy-connections.view", "dhole.dynamics.legacy-connections.upsert", "dhole.dynamics.legacy-connections.rotate-secret", "dhole.dynamics.console.view-overview", "dhole.dynamics.console.view-jobs", "dhole.dynamics.console.view-audit", "dhole.dynamics.console.view-observations", "dhole.dynamics.console.view-schedules", "dhole.dynamics.console.view-diagnostics" };
        var elevated = new[] { "dhole.dynamics.clients.view", "dhole.dynamics.clients.register", "dhole.dynamics.grants.view", "dhole.dynamics.grants.upsert", "dhole.dynamics.records.search", "dhole.dynamics.records.view-detail", "dhole.dynamics.records.create", "dhole.dynamics.records.edit", "dhole.dynamics.records.delete", "dhole.dynamics.event-automations.view", "dhole.dynamics.event-automations.upsert", "dhole.dynamics.event-automations.view-pricing-fields" };
        var all = normal.Concat(elevated).ToArray();
        var grants = GranularScopeGrantMigration.ExistingGrants;
        CollectionAssert.AreEquivalent(normal, grants["dynamics.admin"]);
        CollectionAssert.AreEquivalent(all, grants["dynamics.security.admin"]);
        Assert.AreEqual(25, all.Distinct().Count());
    }
}
