using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class PricingCostNewsGranularScopeTests
{
    [TestMethod]
    public void Each_new_scope_migrates_only_from_its_previous_permission()
    {
        var assembly = typeof(DatabaseSeeder).Assembly;
        var migration = assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants")!.GetValue(null)!;
        var catalog = assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var codes = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).ToArray();
        var expected = new Dictionary<string,string>
        {
            ["dhole.pricing.costs.export"] = "pricing.cost.view",
            ["dhole.pricing.costs.view-detail"] = "pricing.cost.view",
            ["dhole.pricing.costs.view-route-ports"] = "pricing.cost.view",
            ["dhole.pricing.costs.edit-route-ports"] = "pricing.cost.update",
            ["dhole.pricing.costs.view-payees"] = "pricing.cost.view",
            ["dhole.pricing.costs.view-payee"] = "pricing.cost.view",
            ["dhole.pricing.costs.edit-payee"] = "pricing.cost.update",
            ["dhole.pricing.logistics-news.create"] = "pricing.import-fcl-rate.review",
            ["dhole.pricing.logistics-news.reprocess"] = "pricing.import-fcl-rate.review",
            ["dhole.pricing.logistics-news.set-active"] = "pricing.import-fcl-rate.review",
        };
        foreach (var (scope, source) in expected)
        {
            Assert.AreEqual(1, codes.Count(c => c == scope), scope);
            CollectionAssert.AreEquivalent(new[] { source }, grants.Where(g => g.Value.Contains(scope)).Select(g => g.Key).ToArray(), scope);
        }
    }
}
