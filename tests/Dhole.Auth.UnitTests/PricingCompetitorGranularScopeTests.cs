using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class PricingCompetitorGranularScopeTests
{
    [TestMethod]
    public void Every_competitor_action_preserves_exact_legacy_source()
    {
        var assembly = typeof(DatabaseSeeder).Assembly;
        var migration = assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants")!.GetValue(null)!;
        var catalog = assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var codes = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).ToArray();
        var expected = new Dictionary<string, string>
        {
            ["dhole.pricing.competitor-analyses.view"] = "pricing.competitor-analysis.manage",
            ["dhole.pricing.competitor-analyses.create"] = "pricing.competitor-analysis.manage",
            ["dhole.pricing.competitor-analyses.edit-validity"] = "pricing.competitor-analysis.manage",
            ["dhole.pricing.competitor-analyses.delete"] = "pricing.competitor-analysis.manage",
            ["dhole.pricing.competitor-tariffs.view"] = "pricing.rate.view",
            ["dhole.pricing.competitor-tariffs.view-matching"] = "pricing.rate.view",
            ["dhole.pricing.competitor-tariffs.view-observations"] = "pricing.rate.view",
            ["dhole.pricing.competitor-tariffs.view-detail"] = "pricing.rate.view",
            ["dhole.pricing.competitor-tariffs.import"] = "pricing.rate.create",
            ["dhole.pricing.competitor-tariffs.retry-import"] = "pricing.rate.create",
            ["dhole.pricing.competitor-tariffs.create"] = "pricing.rate.create",
            ["dhole.pricing.competitor-tariffs.edit-routes"] = "pricing.rate.update",
            ["dhole.pricing.competitor-tariffs.review-observation"] = "pricing.rate.update",
            ["dhole.pricing.competitor-tariffs.edit"] = "pricing.rate.update",
            ["dhole.pricing.competitor-tariffs.delete"] = "pricing.rate.delete",
        };
        CollectionAssert.AreEquivalent(expected.Keys.ToArray(), codes.Where(x => x.StartsWith("dhole.pricing.competitor-tariffs.", StringComparison.Ordinal) || x.StartsWith("dhole.pricing.competitor-analyses.", StringComparison.Ordinal)).ToArray());
        foreach (var (scope, source) in expected)
        {
            Assert.AreEqual(1, codes.Count(c => c == scope), scope);
            CollectionAssert.AreEquivalent(new[] { source }, grants.Where(g => g.Value.Contains(scope)).Select(g => g.Key).ToArray(), scope);
        }
    }
}
