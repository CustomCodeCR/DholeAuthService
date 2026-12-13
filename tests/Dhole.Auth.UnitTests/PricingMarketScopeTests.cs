using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class PricingMarketScopeTests
{
    [TestMethod]
    public void MarketScopesHaveExactLegacyGrantSources()
    {
        var assembly = typeof(DatabaseSeeder).Assembly;
        var migration = assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants")!.GetValue(null)!;
        var catalog = assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var codes = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).ToArray();
        var expected = new Dictionary<string, string[]>
        {
            ["dhole.pricing.market-benchmark.calculate"] = ["pricing.market-benchmark.calculate"],
            ["dhole.pricing.market-benchmark.view-coverage"] = ["pricing.market-benchmark.calculate"],
            ["dhole.pricing.market-benchmark.view"] = ["pricing.market-benchmark.view"],
            ["dhole.pricing.auto-pricing.calculate"] = ["pricing.auto-pricing.calculate"],
            ["dhole.pricing.auto-pricing.recalculate"] = ["pricing.auto-pricing.calculate"],
            ["dhole.pricing.auto-pricing.view"] = ["pricing.auto-pricing.view"],
            ["dhole.pricing.auto-pricing.apply"] = ["pricing.auto-pricing.apply"],
            ["dhole.pricing.auto-pricing.override"] = ["pricing.auto-pricing.override"],
            ["dhole.pricing.auto-pricing.approve"] = ["pricing.auto-pricing.approve"],
        };
        foreach (var (scope, sources) in expected)
        {
            Assert.AreEqual(1, codes.Count(x => x == scope), scope);
            CollectionAssert.AreEquivalent(sources, grants.Where(g => g.Value.Contains(scope)).Select(g => g.Key).ToArray(), scope);
        }
    }
}
