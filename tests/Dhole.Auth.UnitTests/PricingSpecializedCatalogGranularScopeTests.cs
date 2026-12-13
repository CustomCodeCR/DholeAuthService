using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class PricingSpecializedCatalogGranularScopeTests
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
        var expected = new Dictionary<string,string[]>
        {
            ["dhole.pricing.rate-term-items.view"] = ["pricing.rate-term.view"],
            ["dhole.pricing.rate-term-items.select"] = ["pricing.rate-term.select"],
            ["dhole.pricing.rate-term-items.create"] = ["pricing.rate-term.create"],
            ["dhole.pricing.rate-term-items.edit"] = ["pricing.rate-term.update"],
            ["dhole.pricing.rate-term-items.set-active"] = ["pricing.rate-term.set-active"],
            ["dhole.pricing.rate-term-items.delete"] = ["pricing.rate-term.delete"],
            ["dhole.pricing.lcl-rate-sources.view-coloaders"] = ["pricing.rate.view"],
            ["dhole.pricing.rates.view-comments"] = ["pricing.rate.view"],
            ["dhole.pricing.rates.view-update-eligibility"] = ["pricing.rate.view"],
            ["dhole.pricing.import-rates.view-panama-continuation"] = ["pricing.workspace.access"],
            ["dhole.pricing.cabys.search"] = ["pricing.workspace.access", "operations.catalog.cabys.read"],
            ["dhole.pricing.panama-continuation.view-land"] = ["pricing.cost.select"],
            ["dhole.pricing.import-rates.create-manual-ocean-freight"] = ["pricing.manual-ocean-freight.create"],
        };
        foreach (var (scope, source) in expected)
        {
            Assert.AreEqual(1, codes.Count(c => c == scope), scope);
            CollectionAssert.AreEquivalent(source, grants.Where(g => g.Value.Contains(scope)).Select(g => g.Key).ToArray(), scope);
        }
    }
}
