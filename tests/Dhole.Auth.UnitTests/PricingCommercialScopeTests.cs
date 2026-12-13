using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class PricingCommercialScopeTests
{
    [TestMethod]
    public void CommercialScopesHaveExactLegacyGrantSources()
    {
        var assembly = typeof(DatabaseSeeder).Assembly;
        var migration = assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants")!.GetValue(null)!;
        var catalog = assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var codes = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).ToArray();
        var expected = new Dictionary<string, string[]>
        {
            ["dhole.pricing.seller-visibility.view-mine"] = ["pricing.rate-request.create", "pricing.rate-request.view-selected", "pricing.rate-request.view-all"],
            ["dhole.pricing.seller-visibility.view-mine-options"] = ["pricing.rate-request.create"],
            ["dhole.pricing.seller-visibility.view-assignment-options"] = ["pricing.seller.assignment.manage"],
            ["dhole.pricing.seller-visibility.view-assignments"] = ["pricing.seller.assignment.manage"],
            ["dhole.pricing.seller-visibility.edit-assignments"] = ["pricing.seller.assignment.manage"],
            ["dhole.pricing.rate-requests.view-report"] = ["pricing.rate-request.view-selected", "pricing.rate-request.view-all", "pricing.rate-request.report.view-all"],
            ["dhole.pricing.rate-requests.export-report"] = ["pricing.rate-request.view-selected", "pricing.rate-request.view-all", "pricing.rate-request.report.view-all"],
            ["dhole.pricing.rate-requests.view-operational-report"] = ["pricing.rate-request.create", "pricing.rate-request.view-selected", "pricing.rate-request.view-all", "pricing.rate-request.report.view-all", "pricing.rate.create", "pricing.rate.update"],
            ["dhole.pricing.quotation-reports.view-basic"] = ["pricing.rate-request.view-all"],
            ["dhole.pricing.quotation-reports.export-basic"] = ["pricing.rate-request.view-all"],
            ["dhole.pricing.quotation-reports.view-commercial"] = ["pricing.rate-request.view-all"],
            ["dhole.pricing.quotation-reports.export-commercial"] = ["pricing.rate-request.view-all", "pricing.rate.report.export"],
        };
        foreach (var (scope, sources) in expected)
        {
            Assert.AreEqual(1, codes.Count(x => x == scope), scope);
            CollectionAssert.AreEquivalent(sources, grants.Where(g => g.Value.Contains(scope)).Select(g => g.Key).ToArray(), scope);
        }
    }
}
