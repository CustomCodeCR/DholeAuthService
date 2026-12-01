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
    }
}
