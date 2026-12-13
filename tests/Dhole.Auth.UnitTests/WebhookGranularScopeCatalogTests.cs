using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class WebhookGranularScopeCatalogTests
{
    [TestMethod]
    public void ExactScopesAndLegacyMigrationAreComplete()
    {
        var assembly = typeof(DatabaseSeeder).Assembly;
        var catalog = assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var actual = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).Where(x => x.StartsWith("dhole.integrations.", StringComparison.Ordinal)).ToArray();
        var expected = new[] { "dhole.integrations.webhooks.status.view", "dhole.integrations.webhooks.subscriptions.view", "dhole.integrations.webhooks.receipts.view", "dhole.integrations.carriers.status.view", "dhole.integrations.webhooks.subscriptions.create", "dhole.integrations.webhooks.subscriptions.edit", "dhole.integrations.webhooks.oauth.credentials.issue", "dhole.integrations.webhooks.subscriptions.set-enabled", "dhole.integrations.carriers.credentials.edit", "dhole.integrations.carriers.endpoints.test" };
        CollectionAssert.AreEquivalent(expected, actual);
        var migration = assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants")!.GetValue(null)!;
        CollectionAssert.AreEquivalent(expected.Take(4).ToArray(), grants["integrations.webhooks.read"]);
        CollectionAssert.AreEquivalent(expected.Skip(4).ToArray(), grants["integrations.webhooks.manage"]);
    }
}
