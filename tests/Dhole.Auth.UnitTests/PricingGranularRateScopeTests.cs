using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class PricingGranularRateScopeTests
{
    [TestMethod]
    public void Rate_grants_match_previous_capabilities()
    {
        var assembly = typeof(DatabaseSeeder).Assembly;
        var migration = assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants")!.GetValue(null)!;
        var catalog = assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var codes = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).ToArray();
        CollectionAssert.AreEquivalent(new[] { "dhole.pricing.rates.view-dashboard", "dhole.pricing.rates.view-detail", "dhole.pricing.rates.view-revisions", "dhole.pricing.rates.view-report-template", "dhole.pricing.rates.view-usd-crc", "dhole.pricing.rates.view-eur-usd", "dhole.pricing.rates.view-group", "dhole.pricing.rates.view-comments", "dhole.pricing.rates.view-update-eligibility", "dhole.pricing.rates.view-list", "dhole.pricing.rates.realtime-access", "dhole.pricing.rates.view-crm-account", "dhole.pricing.rates.view-crm-account-dashboard", "dhole.pricing.rates.view-crm-lead", "dhole.pricing.rates.view-crm-lead-dashboard", "dhole.pricing.rates.view-crm-legacy-catalog", "dhole.pricing.rates.view-crm-legacy-candidates" }, grants["pricing.rate.view"].Where(s => s.StartsWith("dhole.pricing.rates.", StringComparison.Ordinal)).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.pricing.rates.create-group", "dhole.pricing.rates.duplicate", "dhole.pricing.rates.edit-comments", "dhole.pricing.rates.create" }, grants["pricing.rate.create"].Where(s => s.StartsWith("dhole.pricing.rates.", StringComparison.Ordinal)).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.pricing.rates.select-group", "dhole.pricing.rates.resend-revision", "dhole.pricing.rates.retry-acceptance-email", "dhole.pricing.rates.resend-acceptance-email", "dhole.pricing.rates.edit-comments", "dhole.pricing.rates.assign-idtra", "dhole.pricing.rates.sync-crm-account", "dhole.pricing.rates.reconcile-crm-legacy-lead", "dhole.pricing.rates.reconcile-crm-legacy", "dhole.pricing.rates.edit", "dhole.pricing.rates.edit-status" }, grants["pricing.rate.update"].Where(s => s.StartsWith("dhole.pricing.rates.", StringComparison.Ordinal)).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.pricing.rates.reject-margin", "dhole.pricing.rates.assign-idtra", "dhole.pricing.rates.approve-margin", "dhole.pricing.rates.edit-status" }, grants["pricing.rate.approve-low-margin"].Where(s => s.StartsWith("dhole.pricing.rates.", StringComparison.Ordinal)).ToArray());
        var migrated = new[] { "pricing.rate.view", "pricing.rate.create", "pricing.rate.update", "pricing.rate.approve-low-margin" }.SelectMany(k => grants[k]).Where(s => s.StartsWith("dhole.pricing.rates.", StringComparison.Ordinal)).ToArray();
        Assert.AreEqual(33, migrated.Distinct().Count());
        foreach (var code in migrated) Assert.AreEqual(1, codes.Count(c => c == code));
        CollectionAssert.Contains(grants["pricing.rate.view"], "dhole.auditlogs.pricing-rate-history.view");
    }
}
