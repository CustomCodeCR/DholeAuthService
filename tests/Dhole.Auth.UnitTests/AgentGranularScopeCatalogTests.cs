using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;
[TestClass]
public sealed class AgentGranularScopeCatalogTests
{
    [TestMethod]
    public void EndpointScopesAndMigrationAreExplicit()
    {
        var assembly = typeof(DatabaseSeeder).Assembly;
        var catalog = assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var actual = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).Where(x => x.StartsWith("dhole.agent.", StringComparison.Ordinal) && !x.StartsWith("dhole.agent.internal.", StringComparison.Ordinal)).ToArray();
        CollectionAssert.AreEquivalent(new[] { "dhole.agent.providers.view", "dhole.agent.providers.view-detail", "dhole.agent.providers.create", "dhole.agent.providers.edit", "dhole.agent.providers.set-active", "dhole.agent.definitions.view", "dhole.agent.definitions.view-detail", "dhole.agent.definitions.create", "dhole.agent.definitions.edit", "dhole.agent.definitions.set-active", "dhole.agent.credentials.view", "dhole.agent.credentials.view-detail", "dhole.agent.credentials.create", "dhole.agent.credentials.edit", "dhole.agent.credentials.set-active", "dhole.agent.credentials.verify" }, actual);
        var migration = assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants")!.GetValue(null)!;
        CollectionAssert.AreEquivalent(new[] { "dhole.agent.providers.view", "dhole.agent.providers.view-detail" }, grants["agent.providers.view"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.agent.providers.create", "dhole.agent.providers.edit", "dhole.agent.providers.set-active" }, grants["agent.providers.manage"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.agent.definitions.view", "dhole.agent.definitions.view-detail" }, grants["agent.definitions.view"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.agent.definitions.create", "dhole.agent.definitions.edit", "dhole.agent.definitions.set-active" }, grants["agent.definitions.manage"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.agent.credentials.view", "dhole.agent.credentials.view-detail" }, grants["agent.credentials.view"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.agent.credentials.create", "dhole.agent.credentials.edit", "dhole.agent.credentials.set-active" }, grants["agent.credentials.manage"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.agent.credentials.verify" }, grants["agent.credentials.verify"]);
    }
}
