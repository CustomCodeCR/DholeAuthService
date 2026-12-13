using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class AiCatalogContentAnalyticsScopeTests
{
    [TestMethod]
    public void CatalogCapabilitiesMigrateOnlyEquivalentGrantsAndReportsRequireExplicitAssignment()
    {
        var assembly = typeof(DatabaseSeeder).Assembly;
        var migration = assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants")!.GetValue(null)!;
        var catalog = assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var codes = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).ToArray();
        var expected = new (string Legacy, string Scope)[] {
            ("ai.connection.view", "dhole.ai.connections.view"),
            ("ai.connection.view", "dhole.ai.connections.view-detail"),
            ("ai.model.view", "dhole.ai.models.view"),
            ("ai.model.view", "dhole.ai.models.view-detail"),
            ("ai.profile.view", "dhole.ai.profiles.view"),
            ("ai.profile.view", "dhole.ai.profiles.view-detail"),
            ("ai.profile.view", "dhole.ai.profiles.view-by-key"),
            ("ai.prompt-template.view", "dhole.ai.prompt-templates.view"),
            ("ai.prompt-template.view", "dhole.ai.prompt-templates.view-detail"),
        };
        foreach (var (legacy, scope) in expected)
        {
            Assert.AreEqual(1, codes.Count(x => x == scope), scope);
            CollectionAssert.AreEquivalent(new[] { legacy }, grants.Where(x => x.Value.Contains(scope)).Select(x => x.Key).ToArray(), scope);
        }
        foreach (var scope in new[] { "dhole.reports.content-analytics.summary.view", "dhole.reports.content-analytics.pages.view", "dhole.reports.content-analytics.campaigns.view", "dhole.reports.content-analytics.forms.view", "dhole.reports.content-analytics.interactions.view", "dhole.reports.tabular.generate" })
        {
            Assert.AreEqual(1, codes.Count(x => x == scope), scope);
            Assert.IsFalse(grants.Values.Any(items => items.Contains(scope)), scope);
        }
    }
}
