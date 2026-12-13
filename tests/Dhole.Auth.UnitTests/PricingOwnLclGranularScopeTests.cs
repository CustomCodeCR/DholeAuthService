using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class PricingOwnLclGranularScopeTests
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
            ["dhole.pricing.own-lcl-consolidations.view"] = ["pricing.own-lcl-consolidation.view", "pricing.rate.view"],
            ["dhole.pricing.own-lcl-consolidations.view-detail"] = ["pricing.own-lcl-consolidation.view", "pricing.rate.view"],
            ["dhole.pricing.own-lcl-consolidations.view-quotes"] = ["pricing.own-lcl-consolidation.view", "pricing.rate.view"],
            ["dhole.pricing.own-lcl-consolidations.view-fob-scenarios"] = ["pricing.own-lcl-consolidation.view", "pricing.rate.view"],
            ["dhole.pricing.own-lcl-consolidations.view-pricing-lines"] = ["pricing.own-lcl-consolidation.view", "pricing.rate.view"],
            ["dhole.pricing.own-lcl-automation.view-destination-preview"] = ["pricing.own-lcl-consolidation.view", "pricing.rate.view"],
            ["dhole.pricing.own-lcl-automation.view-pricing-lines-preview"] = ["pricing.own-lcl-consolidation.view", "pricing.rate.view", "pricing.own-lcl-consolidation.create"],
            ["dhole.pricing.own-lcl-automation.view-consolidation"] = ["pricing.own-lcl-consolidation.view", "pricing.rate.view"],
            ["dhole.pricing.own-lcl-schedules.view"] = ["pricing.own-lcl-consolidation.view", "operations.consolidation-itinerary.read"],
            ["dhole.pricing.own-lcl-consolidations.create"] = ["pricing.own-lcl-consolidation.create"],
            ["dhole.pricing.own-lcl-automation.create-consolidation"] = ["pricing.own-lcl-consolidation.create"],
            ["dhole.pricing.own-lcl-consolidations.rename"] = ["pricing.own-lcl-consolidation.update"],
            ["dhole.pricing.own-lcl-consolidations.edit"] = ["pricing.own-lcl-consolidation.update"],
            ["dhole.pricing.own-lcl-consolidations.edit-fob-scenarios"] = ["pricing.own-lcl-consolidation.update"],
            ["dhole.pricing.own-lcl-consolidations.edit-cost-overrides"] = ["pricing.own-lcl-consolidation.update"],
            ["dhole.pricing.own-lcl-consolidations.edit-pricing-lines"] = ["pricing.own-lcl-consolidation.update"],
            ["dhole.pricing.own-lcl-automation.edit-consolidation"] = ["pricing.own-lcl-consolidation.update"],
            ["dhole.pricing.own-lcl-schedules.edit"] = ["pricing.own-lcl-consolidation.update", "operations.consolidation-itinerary.manage"],
            ["dhole.pricing.own-lcl-consolidations.calculate"] = ["pricing.rate.create"],
            ["dhole.pricing.own-lcl-route-matrix.calculate"] = ["pricing.rate.create"],
        };
        foreach (var (scope, source) in expected)
        {
            Assert.AreEqual(1, codes.Count(c => c == scope), scope);
            CollectionAssert.AreEquivalent(source, grants.Where(g => g.Value.Contains(scope)).Select(g => g.Key).ToArray(), scope);
        }
    }
}
