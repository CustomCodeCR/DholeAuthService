using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class PricingCatalogTariffGranularScopeTests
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
            ["dhole.pricing.costs.realtime-access"] = "pricing.workspace.access",
            ["dhole.pricing.costs.select"] = "pricing.workspace.access",
            ["dhole.pricing.costs.view-wizard-bundle"] = "pricing.workspace.access",
            ["dhole.pricing.logistics-news.view"] = "pricing.workspace.access",
            ["dhole.pricing.logistics-news.view-impacts"] = "pricing.workspace.access",
            ["dhole.pricing.commercial-terms.resolve"] = "pricing.workspace.access",
            ["dhole.pricing.ftl-tariffs.view"] = "pricing.workspace.access",
            ["dhole.pricing.ftl-tariffs.resolve"] = "pricing.workspace.access",
            ["dhole.pricing.costs.view"] = "pricing.cost.view",
            ["dhole.pricing.costs.create"] = "pricing.cost.create",
            ["dhole.pricing.ftl-tariffs.create"] = "pricing.cost.create",
            ["dhole.pricing.costs.edit"] = "pricing.cost.update",
            ["dhole.pricing.ftl-tariffs.edit"] = "pricing.cost.update",
            ["dhole.pricing.ftl-tariffs.import"] = "pricing.cost.update",
            ["dhole.pricing.ftl-tariffs.seed-defaults"] = "pricing.cost.update",
            ["dhole.pricing.ftl-tariffs.edit-batch"] = "pricing.cost.update",
            ["dhole.pricing.costs.set-active"] = "pricing.cost.set-active",
            ["dhole.pricing.costs.delete"] = "pricing.cost.delete",
            ["dhole.pricing.carrier-free-day-rules.view"] = "pricing.rate-term.view",
            ["dhole.pricing.rate-term-blocks.view"] = "pricing.rate-term.view",
            ["dhole.pricing.carrier-free-day-rules.resolve"] = "pricing.rate-term.select",
            ["dhole.pricing.rate-term-blocks.resolve"] = "pricing.rate-term.select",
            ["dhole.pricing.carrier-free-day-rules.create"] = "pricing.rate-term.create",
            ["dhole.pricing.rate-term-blocks.create"] = "pricing.rate-term.create",
            ["dhole.pricing.carrier-free-day-rules.edit"] = "pricing.rate-term.update",
            ["dhole.pricing.rate-term-blocks.edit"] = "pricing.rate-term.update",
            ["dhole.pricing.carrier-free-day-rules.delete"] = "pricing.rate-term.delete",
            ["dhole.pricing.rate-term-blocks.delete"] = "pricing.rate-term.delete",
        };
        foreach (var (scope, source) in expected)
        {
            Assert.AreEqual(1, codes.Count(c => c == scope), scope);
            CollectionAssert.AreEquivalent(new[] { source }, grants.Where(g => g.Value.Contains(scope)).Select(g => g.Key).ToArray(), scope);
        }
    }
}
