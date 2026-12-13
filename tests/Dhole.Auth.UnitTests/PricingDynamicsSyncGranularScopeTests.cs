using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class PricingDynamicsSyncGranularScopeTests
{
    [TestMethod]
    public void Every_action_has_exact_legacy_sources_and_recovery_remains_elevated()
    {
        var assembly = typeof(DatabaseSeeder).Assembly;
        var migration = assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants")!.GetValue(null)!;
        var catalog = assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var codes = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).ToArray();
        var expected = new Dictionary<string, string[]>
        {
            ["dhole.pricing.dynamics-sync.view-detail"] = ["pricing.rate.view"],
            ["dhole.pricing.dynamics-sync.view-issues"] = ["pricing.rate.approve-low-margin", "dynamics.admin", "dynamics.security.admin"],
            ["dhole.pricing.dynamics-sync.view-queue"] = ["pricing.rate.approve-low-margin", "dynamics.admin", "dynamics.security.admin"],
            ["dhole.pricing.dynamics-sync.view-eligible-rates"] = ["pricing.rate.approve-low-margin", "dynamics.admin", "dynamics.security.admin"],
            ["dhole.pricing.dynamics-sync.view-write-readiness"] = ["pricing.rate.approve-low-margin", "dynamics.admin", "dynamics.security.admin"],
            ["dhole.pricing.dynamics-sync.retry"] = ["pricing.rate.approve-low-margin", "dynamics.admin", "dynamics.security.admin"],
            ["dhole.pricing.dynamics-sync.resume-linked-legacy"] = ["pricing.rate.approve-low-margin", "dynamics.admin", "dynamics.security.admin"],
            ["dhole.pricing.dynamics-sync.enqueue"] = ["pricing.rate.approve-low-margin", "dynamics.admin", "dynamics.security.admin"],
            ["dhole.pricing.dynamics-sync.validate"] = ["pricing.rate.approve-low-margin", "dynamics.admin", "dynamics.security.admin"],
            ["dhole.pricing.dynamics-sync.recover-rejected"] = ["dynamics.security.admin"],
            ["dhole.pricing.dynamics-sync.reconcile-confirmed"] = ["dynamics.security.admin"],
            ["dhole.pricing.dynamics-sync.reconcile-existing"] = ["dynamics.security.admin"],
            ["dhole.pricing.dynamics-sync.reconcile-confirmed-revision"] = ["dynamics.security.admin"],
            ["dhole.pricing.dynamics-sync.reconcile-existing-revision"] = ["dynamics.security.admin"],
            ["dhole.pricing.dynamics-sync.close-superseded-revision"] = ["dynamics.security.admin"],
            ["dhole.pricing.dynamics-sync.resume-partial"] = ["dynamics.security.admin"],
            ["dhole.pricing.dynamics-sync.adopt-single-line"] = ["dynamics.security.admin"],
        };
        CollectionAssert.AreEquivalent(expected.Keys.ToArray(), codes.Where(x => x.StartsWith("dhole.pricing.dynamics-sync.", StringComparison.Ordinal)).ToArray());
        foreach (var (scope, source) in expected)
        {
            Assert.AreEqual(1, codes.Count(c => c == scope), scope);
            CollectionAssert.AreEquivalent(source, grants.Where(g => g.Value.Contains(scope)).Select(g => g.Key).ToArray(), scope);
        }
    }
}
