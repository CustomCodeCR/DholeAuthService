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
        var normal = new[] { "dhole.dynamics.connections.view", "dhole.dynamics.connections.upsert", "dhole.dynamics.connections.rotate-secret", "dhole.dynamics.connections.test", "dhole.dynamics.legacy-connections.view", "dhole.dynamics.legacy-connections.upsert", "dhole.dynamics.legacy-connections.rotate-secret", "dhole.dynamics.console.view-overview", "dhole.dynamics.console.view-jobs", "dhole.dynamics.console.view-audit", "dhole.dynamics.console.view-observations", "dhole.dynamics.console.view-schedules", "dhole.dynamics.console.view-diagnostics", "dhole.dynamics.metadata.view", "dhole.dynamics.metadata.view-diff", "dhole.dynamics.metadata.view-policies", "dhole.dynamics.metadata.refresh", "dhole.dynamics.metadata.set-entity-enabled", "dhole.dynamics.metadata.edit-field-policy", "dhole.dynamics.metadata.view-schedule", "dhole.dynamics.metadata.edit-schedule", "dhole.dynamics.templates.view", "dhole.dynamics.templates.view-detail", "dhole.dynamics.templates.create-version", "dhole.dynamics.templates.preview-version", "dhole.dynamics.templates.activate", "dhole.dynamics.templates.export", "dhole.dynamics.templates.import", "dhole.dynamics.references.view", "dhole.dynamics.jobs.view", "dhole.dynamics.jobs.view-detail", "dhole.dynamics.sync.view", "dhole.dynamics.sync.view-checkpoints", "dhole.dynamics.jobs.view-stats", "dhole.dynamics.job-alerts.view", "dhole.dynamics.job-retention.view", "dhole.dynamics.saved-queries.view", "dhole.dynamics.saved-queries.upsert", "dhole.dynamics.saved-queries.set-enabled", "dhole.dynamics.legacy-migration.view-inventory", "dhole.dynamics.legacy-migration.view-preview", "dhole.dynamics.legacy-migration.view-history" };
        var elevated = new[] { "dhole.dynamics.clients.view", "dhole.dynamics.clients.register", "dhole.dynamics.grants.view", "dhole.dynamics.grants.upsert", "dhole.dynamics.records.search", "dhole.dynamics.records.view-detail", "dhole.dynamics.records.create", "dhole.dynamics.records.edit", "dhole.dynamics.records.delete", "dhole.dynamics.event-automations.view", "dhole.dynamics.event-automations.upsert", "dhole.dynamics.event-automations.view-pricing-fields", "dhole.dynamics.metadata.view-choices", "dhole.dynamics.metadata.refresh-alternate-keys", "dhole.dynamics.metadata.create-alternate-key", "dhole.dynamics.metadata.bulk-enable-fields", "dhole.dynamics.metadata.prepare-quote-integration", "dhole.dynamics.references.upsert", "dhole.dynamics.allowed-actions.view", "dhole.dynamics.allowed-actions.upsert", "dhole.dynamics.allowed-actions.set-enabled", "dhole.dynamics.jobs.view-realtime", "dhole.dynamics.jobs.enqueue", "dhole.dynamics.jobs.replay", "dhole.dynamics.sync.edit", "dhole.dynamics.job-retention.edit", "dhole.dynamics.job-alerts.acknowledge", "dhole.dynamics.job-audit.export", "dhole.dynamics.integration-keys.view", "dhole.dynamics.integration-keys.create", "dhole.dynamics.integration-keys.edit-access", "dhole.dynamics.integration-keys.revoke", "dhole.dynamics.crud-keys.view", "dhole.dynamics.crud-keys.create", "dhole.dynamics.crud-keys.rebind", "dhole.dynamics.crud-keys.revoke", "dhole.dynamics.legacy-migration.import" };
        elevated = elevated.Concat(new[] { "dhole.dynamics.delete-policies.view", "dhole.dynamics.delete-policies.edit", "dhole.dynamics.write-operations.view", "dhole.dynamics.write-operations.reconcile", "dhole.dynamics.quotes.reconcile", "dhole.dynamics.quote-total-grants.create", "dhole.dynamics.quote-sync-ledger.view", "dhole.dynamics.quote-sync-ledger.link-legacy" }).ToArray();
        var all = normal.Concat(elevated).ToArray();
        var assembly = typeof(DatabaseSeeder).Assembly;
        var migration = assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants")!.GetValue(null)!;
        var catalog = assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var actual = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).Where(x => x.StartsWith("dhole.dynamics.", StringComparison.Ordinal) && !x.StartsWith("dhole.dynamics.internal.", StringComparison.Ordinal)).ToArray();
        foreach (var scope in all) CollectionAssert.Contains(actual, scope);
        CollectionAssert.AreEquivalent(normal, grants["dynamics.admin"].Where(s => s.StartsWith("dhole.dynamics.", StringComparison.Ordinal)).ToArray());
        CollectionAssert.AreEquivalent(all, grants["dynamics.security.admin"].Where(s => s.StartsWith("dhole.dynamics.", StringComparison.Ordinal)).ToArray());
        Assert.AreEqual(87, all.Distinct().Count());
    }
}
