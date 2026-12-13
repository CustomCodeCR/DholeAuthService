using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class PricingDashboardLookupGranularScopeTests
{
    [TestMethod]
    public void DashboardAndLookupScopesHaveIndependentGrantOrigins()
    {
        var assembly = typeof(DatabaseSeeder).Assembly;
        var migration = assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants")!.GetValue(null)!;
        var catalog = assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var codes = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).ToArray();
        var baseline = (string[])assembly.GetType("Dhole.Auth.Persistence.Seed.NotificationInboxInitialGrants", true)!.GetField("Codes")!.GetValue(null)!;
        foreach (var scope in new[] { "dhole.pricing.seller-rates.view-dashboard", "dhole.pricing.rate-requests.view-dashboard" })
        {
            Assert.AreEqual(1, codes.Count(x => x == scope), scope);
            CollectionAssert.AreEquivalent(new[] { "pricing.rate-request.view-all" }, grants.Where(g => g.Value.Contains(scope)).Select(g => g.Key).ToArray(), scope);
            CollectionAssert.DoesNotContain(baseline, scope);
        }
        foreach (var scope in new[] { "dhole.pricing.lcl.view-route-rules", "dhole.pricing.lcl.calculate-cargo", "dhole.pricing.config.view-catalog", "dhole.pricing.config.view-health", "dhole.pricing.seller-visibility.view-rate-options" })
        {
            Assert.AreEqual(1, codes.Count(x => x == scope), scope);
            Assert.AreEqual(1, baseline.Count(x => x == scope), scope);
            Assert.IsFalse(grants.Any(g => g.Value.Contains(scope)), scope);
        }
    }
}
