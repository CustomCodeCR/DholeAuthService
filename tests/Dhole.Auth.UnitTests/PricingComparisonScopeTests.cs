using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class PricingComparisonScopeTests
{
    [TestMethod]
    public void ComparisonScopesHaveExactLegacyGrantSources()
    {
        var assembly = typeof(DatabaseSeeder).Assembly;
        var migration = assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants")!.GetValue(null)!;
        var catalog = assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var codes = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).ToArray();
        var expected = new Dictionary<string, string[]>
        {
            ["dhole.pricing.rate-comparisons.view"] = ["pricing.rate.view"],
            ["dhole.pricing.rate-comparisons.view-detail"] = ["pricing.rate.view"],
            ["dhole.pricing.rate-comparisons.create-rate"] = ["pricing.rate.create"],
            ["dhole.pricing.rate-comparisons.dismiss"] = ["pricing.rate.update"],
        };
        foreach (var (scope, sources) in expected)
        {
            Assert.AreEqual(1, codes.Count(x => x == scope), scope);
            CollectionAssert.AreEquivalent(sources, grants.Where(g => g.Value.Contains(scope)).Select(g => g.Key).ToArray(), scope);
        }
    }
}
