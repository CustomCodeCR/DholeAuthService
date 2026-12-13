using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class PricingImportRateGranularScopeTests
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
            ["dhole.pricing.import-rates.select"] = "pricing.workspace.access",
            ["dhole.pricing.import-rates.view-decision-dashboard"] = "pricing.workspace.access",
            ["dhole.pricing.import-rates.view-detail"] = "pricing.workspace.access",
            ["dhole.pricing.import-rates.view"] = "pricing.import-fcl-rate.review",
            ["dhole.pricing.import-rates.approve-batch"] = "pricing.import-fcl-rate.review",
            ["dhole.pricing.import-rates.approve"] = "pricing.import-fcl-rate.review",
            ["dhole.pricing.import-rates.edit-poe"] = "pricing.import-fcl-rate.review",
            ["dhole.pricing.import-rates.review"] = "pricing.import-fcl-rate.review",
            ["dhole.pricing.import-rates.reject-batch"] = "pricing.import-fcl-rate.review",
            ["dhole.pricing.import-rates.reject"] = "pricing.import-fcl-rate.review",
            ["dhole.pricing.import-rates.inactivate-batch"] = "pricing.import-fcl-rate.review",
            ["dhole.pricing.import-rates.view-review-queue"] = "pricing.import-fcl-rate.review",
            ["dhole.pricing.import-rates.inactivate"] = "pricing.import-fcl-rate.review",
            ["dhole.pricing.import-rates.create"] = "pricing.import-fcl-rate.create",
            ["dhole.pricing.import-rates.view-extraction-job"] = "pricing.import-fcl-rate.create",
            ["dhole.pricing.import-rates.extract"] = "pricing.import-fcl-rate.create",
            ["dhole.pricing.import-rates.delete-batch"] = "pricing.import-fcl-rate.delete",
        };
        foreach (var (scope, source) in expected)
        {
            Assert.AreEqual(1, codes.Count(c => c == scope), scope);
            CollectionAssert.AreEquivalent(new[] { source }, grants.Where(g => g.Value.Contains(scope)).Select(g => g.Key).ToArray(), scope);
        }
    }
}
