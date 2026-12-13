using System.Reflection;
using System.Collections;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class NotificationMessageScopeCatalogTests
{
    [TestMethod]
    public void ExistingGrantsPreserveOnlyEquivalentActions()
    {
        var assembly = typeof(DatabaseSeeder).Assembly;
        var migration = assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var catalog = assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var codes = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).ToArray();
        CollectionAssert.AreEquivalent(new[] { "dhole.notifications.messages.create", "dhole.notifications.messages.cancel" }, grants["notifications.messages.create"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.notifications.messages.view", "dhole.notifications.messages.view-detail", "dhole.notifications.templates.view", "dhole.notifications.templates.view-detail" }, grants["notifications.messages.view"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.notifications.history.entity.view", "dhole.notifications.history.recipient.view" }, grants["notifications.history.view"]);
        foreach (var scope in new[] { "dhole.notifications.messages.create", "dhole.notifications.messages.view", "dhole.notifications.messages.view-detail", "dhole.notifications.messages.cancel", "dhole.notifications.history.entity.view", "dhole.notifications.history.recipient.view" })
            Assert.AreEqual(1, codes.Count(x => x == scope), scope);
    }
}
