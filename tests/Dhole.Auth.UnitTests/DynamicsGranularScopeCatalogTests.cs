using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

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
        var assembly = typeof(DatabaseSeeder).Assembly;
        var migration = assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants")!.GetValue(null)!;
        var catalog = assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var actual = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).Where(x => x.StartsWith("dhole.dynamics.", StringComparison.Ordinal) && !x.StartsWith("dhole.dynamics.internal.", StringComparison.Ordinal)).ToArray();
        foreach (var scope in all) CollectionAssert.Contains(actual, scope);
        CollectionAssert.AreEquivalent(normal, grants["dynamics.admin"]);
        CollectionAssert.AreEquivalent(all, grants["dynamics.security.admin"]);
        Assert.AreEqual(25, all.Distinct().Count());
    }
}
