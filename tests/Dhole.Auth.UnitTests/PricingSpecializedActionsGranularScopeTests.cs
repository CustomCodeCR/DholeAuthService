using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class PricingSpecializedActionsGranularScopeTests
{
    [TestMethod]
    public void New_actions_have_exact_grant_sources()
    {
        var assembly = typeof(DatabaseSeeder).Assembly;
        var migration = assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants")!.GetValue(null)!;
        var catalog = assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var codes = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).ToArray();
        var expected = new Dictionary<string, string[]>
        {
            ["dhole.pricing.rates.edit-comments"] = ["pricing.rate.create", "pricing.rate.update"],
            ["dhole.pricing.rates.assign-idtra"] = ["pricing.rate.update", "pricing.rate.approve-low-margin"],
            ["dhole.pricing.rates.request-expired-update-approval"] = ["pricing.rate-request.create"],
            ["dhole.pricing.operations-reviews.claim"] = ["pricing.rate.update"],
            ["dhole.pricing.operations-reviews.heartbeat"] = ["pricing.rate.update"],
            ["dhole.pricing.operations-reviews.release"] = ["pricing.rate.update"],
            ["dhole.pricing.operations-reviews.edit-work-status"] = ["pricing.rate.update"],
            ["dhole.pricing.operations-reviews.publish-saved-revision"] = ["pricing.rate.update"],
        };
        foreach (var (scope, source) in expected)
        {
            Assert.AreEqual(1, codes.Count(c => c == scope), scope);
            CollectionAssert.AreEquivalent(source, grants.Where(g => g.Value.Contains(scope)).Select(g => g.Key).ToArray(), scope);
        }
    }
}
