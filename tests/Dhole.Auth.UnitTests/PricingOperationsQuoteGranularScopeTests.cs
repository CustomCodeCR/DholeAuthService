using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class PricingOperationsQuoteGranularScopeTests
{
    [TestMethod]
    public void Every_operations_quote_action_preserves_exact_legacy_source()
    {
        var assembly = typeof(DatabaseSeeder).Assembly;
        var migration = assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants")!.GetValue(null)!;
        var catalog = assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var codes = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).ToArray();
        var expected = new Dictionary<string, string>
        {
            ["dhole.pricing.operations-quotes.search"] = "operations.pricing.quote.read",
            ["dhole.pricing.operations-quotes.view-consolidations"] = "operations.pricing.quote.read",
            ["dhole.pricing.operations-quotes.view-detail"] = "operations.pricing.quote.read",
        };
        CollectionAssert.AreEquivalent(expected.Keys.ToArray(), codes.Where(x => x.StartsWith("dhole.pricing.operations-quotes.", StringComparison.Ordinal)).ToArray());
        foreach (var (scope, source) in expected)
        {
            Assert.AreEqual(1, codes.Count(c => c == scope), scope);
            CollectionAssert.AreEquivalent(new[] { source }, grants.Where(g => g.Value.Contains(scope)).Select(g => g.Key).ToArray(), scope);
        }
    }
}
