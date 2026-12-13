using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class PricingGranularRequestScopeTests
{
    [TestMethod]
    [DataRow("pricing.rate.update", "dhole.pricing.rate-requests.view-linked")]
    [DataRow("pricing.rate.update", "dhole.pricing.rate-requests.view-detail")]
    [DataRow("pricing.rate.update", "dhole.pricing.rate-requests.attach-rate")]
    [DataRow("pricing.rate.update", "dhole.pricing.rate-requests.complete")]
    [DataRow("pricing.rate.update", "dhole.pricing.rate-requests.cancel")]
    [DataRow("pricing.rate.update", "dhole.pricing.rate-requests.return-to-seller")]
    [DataRow("pricing.rate.update", "dhole.pricing.rate-requests.edit-work-status")]
    [DataRow("pricing.rate.update", "dhole.pricing.rate-requests.edit-pricing-route")]
    [DataRow("pricing.rate.update", "dhole.pricing.rate-requests.prepare-modification")]
    [DataRow("pricing.rate.update", "dhole.pricing.rate-requests.claim")]
    [DataRow("pricing.rate.update", "dhole.pricing.rate-requests.heartbeat")]
    [DataRow("pricing.rate.update", "dhole.pricing.rate-requests.release")]
    [DataRow("pricing.rate.update", "dhole.pricing.rate-requests.release-own")]
    [DataRow("pricing.rate.update", "dhole.pricing.rate-requests.release-stale")]
    [DataRow("pricing.rate.update", "dhole.pricing.rate-requests.complete-rate")]
    [DataRow("pricing.rate.view", "dhole.pricing.rate-requests.view-by-rate")]
    [DataRow("pricing.rate.view", "dhole.pricing.rate-requests.view-history")]
    [DataRow("pricing.rate.view", "dhole.pricing.rate-requests.view-open")]
    [DataRow("pricing.rate-request.create", "dhole.pricing.rate-requests.view-mine")]
    [DataRow("pricing.rate-request.create", "dhole.pricing.rate-requests.view-mine-detail")]
    [DataRow("pricing.rate-request.create", "dhole.pricing.rate-requests.edit-mine")]
    [DataRow("pricing.rate-request.create", "dhole.pricing.seller-rates.create-modification")]
    [DataRow("pricing.rate-request.create", "dhole.pricing.seller-rates.view-modification-source")]
    [DataRow("pricing.rate-request.create", "dhole.pricing.seller-rates.view")]
    [DataRow("pricing.rate-request.create", "dhole.pricing.seller-rates.view-detail")]
    [DataRow("pricing.rate-request.create", "dhole.pricing.seller-rates.view-document")]
    [DataRow("pricing.rate-request.create", "dhole.pricing.seller-rates.mark-received")]
    [DataRow("pricing.rate-request.create", "dhole.pricing.seller-rates.edit-status")]
    [DataRow("pricing.rate-request.create", "dhole.pricing.seller-rates.view-options")]
    [DataRow("pricing.rate-request.create", "dhole.pricing.seller-rates.select-group")]
    public void Grant_is_registered_once_and_derived_only_from_prior_capability(string source, string scope)
    {
        var assembly = typeof(DatabaseSeeder).Assembly;
        var migration = assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants")!.GetValue(null)!;
        var catalog = assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        Assert.AreEqual(1, definitions.Cast<object>().Count(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)! == scope));
        CollectionAssert.AreEqual(new[] { source }, grants.Where(g => g.Value.Contains(scope)).Select(g => g.Key).ToArray());
    }
}
