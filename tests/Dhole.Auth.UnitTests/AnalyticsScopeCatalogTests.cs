using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class AnalyticsScopeCatalogTests
{
    [TestMethod]
    public void AnalyticsScopesAreExplicitAndUnique()
    {
        var catalog = typeof(DatabaseSeeder).Assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var actual = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).Where(x => x.StartsWith("analytics.", StringComparison.Ordinal)).ToArray();
        CollectionAssert.AreEquivalent(new[] { "analytics.dashboard.view", "analytics.dashboard.create", "analytics.dashboard.edit", "analytics.dashboard.delete", "analytics.dashboard.share", "analytics.dashboard.publish", "analytics.dashboard.manage", "analytics.datasource.query", "analytics.datasource.manage", "analytics.formula.create", "analytics.formula.manage", "analytics.metric.publish", "analytics.export", "analytics.report.schedule", "analytics.alert.manage", "analytics.goal.manage", "analytics.ai.use" }, actual);
        Assert.AreEqual(actual.Length, actual.Distinct(StringComparer.Ordinal).Count());
        var granular = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).Where(x => x.StartsWith("dhole.analytics.", StringComparison.Ordinal)).ToArray();
        CollectionAssert.AreEquivalent(new[] { "dhole.analytics.datasets.view", "dhole.analytics.datasets.view-detail", "dhole.analytics.metrics.view", "dhole.analytics.catalog-drafts.view", "dhole.analytics.catalog-drafts.view-detail", "dhole.analytics.catalog-drafts.create", "dhole.analytics.status.view", "dhole.analytics.workspace.view", "dhole.analytics.workspace.save", "dhole.analytics.formulas.preview", "dhole.analytics.studio.datasets.view", "dhole.analytics.studio.query.execute" }, granular);
        var migration = typeof(DatabaseSeeder).Assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants")!.GetValue(null)!;
        CollectionAssert.AreEquivalent(new[] { "dhole.analytics.datasets.view", "dhole.analytics.datasets.view-detail", "dhole.analytics.metrics.view", "dhole.analytics.studio.datasets.view", "dhole.analytics.studio.query.execute" }, grants["analytics.datasource.query"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.analytics.status.view", "dhole.analytics.workspace.view" }, grants["analytics.dashboard.view"]);
        foreach (var operation in new[] { "create", "edit", "delete" })
            CollectionAssert.AreEquivalent(new[] { "dhole.analytics.workspace.save" }, grants["analytics.dashboard." + operation]);
        CollectionAssert.AreEquivalent(new[] { "dhole.analytics.formulas.preview" }, grants["analytics.formula.create"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.analytics.catalog-drafts.view", "dhole.analytics.catalog-drafts.view-detail", "dhole.analytics.catalog-drafts.create" }, grants["analytics.datasource.manage"]);
    }
}
