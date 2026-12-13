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
        CollectionAssert.AreEquivalent(new[] { "dhole.agent.providers.view", "dhole.agent.providers.view-detail", "dhole.agent.providers.create", "dhole.agent.providers.edit", "dhole.agent.providers.set-active", "dhole.agent.definitions.view", "dhole.agent.definitions.view-detail", "dhole.agent.definitions.create", "dhole.agent.definitions.edit", "dhole.agent.definitions.set-active", "dhole.agent.credentials.view", "dhole.agent.credentials.view-detail", "dhole.agent.credentials.create", "dhole.agent.credentials.edit", "dhole.agent.credentials.set-active", "dhole.agent.credentials.verify", "dhole.agent.extraction-profiles.view", "dhole.agent.extraction-profiles.view-detail", "dhole.agent.extraction-profiles.create", "dhole.agent.extraction-profiles.edit", "dhole.agent.extraction-profiles.set-active", "dhole.agent.extraction-profiles.delete", "dhole.agent.extraction-profiles.prompt-preview", "dhole.agent.routes.view", "dhole.agent.routes.create", "dhole.agent.routes.edit", "dhole.agent.routes.delete", "dhole.agent.equipment.view", "dhole.agent.equipment.create", "dhole.agent.equipment.edit", "dhole.agent.equipment.delete", "dhole.agent.capture-rules.view", "dhole.agent.capture-rules.create", "dhole.agent.capture-rules.edit", "dhole.agent.capture-rules.delete", "dhole.agent.capture-rules.test", "dhole.agent.extraction-fields.view", "dhole.agent.extraction-fields.create", "dhole.agent.extraction-fields.edit", "dhole.agent.extraction-fields.delete", "dhole.agent.browser-profiles.view", "dhole.agent.browser-profiles.view-detail", "dhole.agent.browser-profiles.create", "dhole.agent.browser-profiles.authenticate", "dhole.agent.browser-profiles.repair-session", "dhole.agent.schedules.view", "dhole.agent.schedules.view-detail", "dhole.agent.schedules.create", "dhole.agent.schedules.edit", "dhole.agent.schedules.set-active", "dhole.agent.schedules.execute", "dhole.agent.executions.view", "dhole.agent.executions.view-detail", "dhole.agent.executions.view-prompt", "dhole.agent.executions.view-result", "dhole.agent.executions.create", "dhole.agent.executions.cancel", "dhole.agent.executions.cancel-queued" }, actual);
        var migration = assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants")!.GetValue(null)!;
        CollectionAssert.AreEquivalent(new[] { "dhole.agent.providers.view", "dhole.agent.providers.view-detail", "dhole.agent.extraction-profiles.view", "dhole.agent.extraction-profiles.view-detail" }, grants["agent.providers.view"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.agent.providers.create", "dhole.agent.providers.edit", "dhole.agent.providers.set-active", "dhole.agent.extraction-profiles.create", "dhole.agent.extraction-profiles.edit", "dhole.agent.extraction-profiles.set-active", "dhole.agent.extraction-profiles.delete" }, grants["agent.providers.manage"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.agent.definitions.view", "dhole.agent.definitions.view-detail" }, grants["agent.definitions.view"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.agent.definitions.create", "dhole.agent.definitions.edit", "dhole.agent.definitions.set-active" }, grants["agent.definitions.manage"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.agent.credentials.view", "dhole.agent.credentials.view-detail" }, grants["agent.credentials.view"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.agent.credentials.create", "dhole.agent.credentials.edit", "dhole.agent.credentials.set-active" }, grants["agent.credentials.manage"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.agent.credentials.verify" }, grants["agent.credentials.verify"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.agent.extraction-profiles.prompt-preview" }, grants["agent.prompts.manage"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.agent.routes.view", "dhole.agent.routes.create", "dhole.agent.routes.edit", "dhole.agent.routes.delete" }, grants["agent.routes.manage"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.agent.equipment.view", "dhole.agent.equipment.create", "dhole.agent.equipment.edit", "dhole.agent.equipment.delete" }, grants["agent.equipment.manage"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.agent.capture-rules.view", "dhole.agent.capture-rules.create", "dhole.agent.capture-rules.edit", "dhole.agent.capture-rules.delete", "dhole.agent.capture-rules.test" }, grants["agent.capture-rules.manage"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.agent.extraction-fields.view", "dhole.agent.extraction-fields.create", "dhole.agent.extraction-fields.edit", "dhole.agent.extraction-fields.delete" }, grants["agent.extraction-fields.manage"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.agent.browser-profiles.view", "dhole.agent.browser-profiles.view-detail" }, grants["agent.browser-profiles.view"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.agent.browser-profiles.create", "dhole.agent.browser-profiles.authenticate", "dhole.agent.browser-profiles.repair-session" }, grants["agent.browser-profiles.authenticate"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.agent.schedules.view", "dhole.agent.schedules.view-detail" }, grants["agent.schedules.view"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.agent.schedules.create" }, grants["agent.schedules.create"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.agent.schedules.edit", "dhole.agent.schedules.set-active" }, grants["agent.schedules.update"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.agent.schedules.execute" }, grants["agent.schedules.execute"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.agent.executions.view", "dhole.agent.executions.view-detail", "dhole.agent.executions.view-prompt", "dhole.agent.executions.view-result" }, grants["agent.executions.view"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.agent.executions.create" }, grants["agent.executions.create"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.agent.executions.cancel", "dhole.agent.executions.cancel-queued" }, grants["agent.executions.cancel"]);
    }
}
