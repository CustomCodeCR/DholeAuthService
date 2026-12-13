using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class PricingCoreRateGranularScopeTests
{
    [TestMethod]
    public void New_core_actions_preserve_exact_legacy_sources()
    {
        var assembly = typeof(DatabaseSeeder).Assembly;
        var migration = assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants")!.GetValue(null)!;
        var catalog = assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var codes = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).ToArray();
        var expected = new Dictionary<string, string>
        {
            ["dhole.pricing.rates.view-list"] = "pricing.rate.view",
            ["dhole.pricing.rates.realtime-access"] = "pricing.rate.view",
            ["dhole.pricing.rates.view-crm-account"] = "pricing.rate.view",
            ["dhole.pricing.rates.view-crm-account-dashboard"] = "pricing.rate.view",
            ["dhole.pricing.rates.view-crm-lead"] = "pricing.rate.view",
            ["dhole.pricing.rates.view-crm-lead-dashboard"] = "pricing.rate.view",
            ["dhole.pricing.rates.view-crm-legacy-catalog"] = "pricing.rate.view",
            ["dhole.pricing.rates.view-crm-legacy-candidates"] = "pricing.rate.view",
            ["dhole.pricing.rates.sync-crm-account"] = "pricing.rate.update",
            ["dhole.pricing.rates.reconcile-crm-legacy-lead"] = "pricing.rate.update",
            ["dhole.pricing.rates.reconcile-crm-legacy"] = "pricing.rate.update",
            ["dhole.pricing.rates.edit"] = "pricing.rate.update",
            ["dhole.pricing.rates.create"] = "pricing.rate.create",
            ["dhole.pricing.rates.approve-margin"] = "pricing.rate.approve-low-margin",
            ["dhole.pricing.rates.generate-document"] = "pricing.rate.report.generate",
            ["dhole.pricing.rates.delete"] = "pricing.rate.delete",
        };
        foreach (var (scope, source) in expected)
        {
            Assert.AreEqual(1, codes.Count(c => c == scope), scope);
            CollectionAssert.AreEquivalent(new[] { source }, grants.Where(g => g.Value.Contains(scope)).Select(g => g.Key).ToArray(), scope);
        }
    }
}
