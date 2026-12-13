using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class PricingConditionalLclGranularScopeTests
{
    [TestMethod]
    public void SensitiveApprovalScopesAreOptInAndOtherOriginsAreExplicit()
    {
        var assembly = typeof(DatabaseSeeder).Assembly;
        var migration = assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants")!.GetValue(null)!;
        var catalog = assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var codes = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).ToArray();
        var baseline = (string[])assembly.GetType("Dhole.Auth.Persistence.Seed.NotificationInboxInitialGrants", true)!.GetField("Codes")!.GetValue(null)!;
        var expected = new Dictionary<string, string[]>
        {
            ["dhole.pricing.rates.edit-status"] = ["pricing.rate.update", "pricing.rate.approve-low-margin", "crm.quote.read"],
            ["dhole.pricing.lcl.view-rate-sources"] = ["pricing.rate.view", "pricing.own-lcl-consolidation.view"],
            ["dhole.pricing.lcl.create-own-consolidation"] = ["pricing.own-lcl-consolidation.create"],
            ["dhole.pricing.lcl.create-coloader-rate"] = ["pricing.rate.create"],
            ["dhole.pricing.lcl.approve-coloader-rate"] = [],
            ["dhole.pricing.rates.view-expired-update-approval"] = [],
            ["dhole.pricing.expired-rate-updates.view-pending"] = [],
            ["dhole.pricing.expired-rate-updates.decide"] = [],
        };
        foreach (var (scope, sources) in expected)
        {
            Assert.AreEqual(1, codes.Count(x => x == scope), scope);
            CollectionAssert.AreEquivalent(sources, grants.Where(g => g.Value.Contains(scope)).Select(g => g.Key).ToArray(), scope);
            Assert.AreEqual(scope == "dhole.pricing.rates.view-expired-update-approval", baseline.Contains(scope), scope);
        }
    }
}
