using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;
namespace Dhole.Auth.UnitTests;
[TestClass]
public sealed class CrmGranularFollowupScopeTests
{
    [TestMethod]
    public void Followup_grants_preserve_prior_capabilities()
    {
        var assembly = typeof(DatabaseSeeder).Assembly;
        var migration = assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants")!.GetValue(null)!;
        var catalog = assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var codes = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).ToArray();
        string[] expected = ["dhole.crm.followup-policies.view", "dhole.crm.followup-policies.upsert", "dhole.crm.followups.view", "dhole.crm.followups.view-detail", "dhole.crm.followups.view-origin", "dhole.crm.followups.view-invitees", "dhole.crm.followups.view-history", "dhole.crm.followups.view-parent-activity", "dhole.crm.followups.create", "dhole.crm.followups.edit-invitees", "dhole.crm.followups.edit-details", "dhole.crm.followups.reschedule", "dhole.crm.followups.complete", "dhole.crm.followups.reopen", "dhole.crm.followups.cancel", "dhole.crm.followups.archive", "dhole.crm.reminders.view", "dhole.crm.messaging.view-outbox", "dhole.crm.reminders.replay"];
        foreach (var code in expected) Assert.AreEqual(1, codes.Count(c => c == code));
        CollectionAssert.AreEquivalent(new[] { "dhole.crm.followup-policies.view", "dhole.crm.followup-policies.upsert", "dhole.crm.followups.view", "dhole.crm.followups.view-detail", "dhole.crm.followups.view-origin", "dhole.crm.followups.view-invitees", "dhole.crm.followups.view-history", "dhole.crm.followups.view-parent-activity", "dhole.crm.followups.create", "dhole.crm.followups.edit-invitees", "dhole.crm.followups.edit-details", "dhole.crm.followups.reschedule", "dhole.crm.followups.complete", "dhole.crm.followups.reopen", "dhole.crm.followups.cancel", "dhole.crm.followups.archive", "dhole.crm.reminders.view" }, grants["crm.followup.manage"].Where(expected.Contains).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.crm.followups.view", "dhole.crm.followups.view-detail", "dhole.crm.followups.view-origin", "dhole.crm.followups.view-invitees", "dhole.crm.followups.view-history", "dhole.crm.followups.view-parent-activity", "dhole.crm.followups.create", "dhole.crm.followups.edit-invitees", "dhole.crm.followups.edit-details", "dhole.crm.followups.reschedule", "dhole.crm.followups.complete", "dhole.crm.followups.reopen", "dhole.crm.followups.cancel", "dhole.crm.followups.archive", "dhole.crm.reminders.view" }, grants["crm.task.manage"].Where(expected.Contains).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.crm.followups.view", "dhole.crm.followups.view-detail", "dhole.crm.followups.view-origin", "dhole.crm.followups.view-invitees", "dhole.crm.followups.view-history", "dhole.crm.followups.view-parent-activity" }, grants["crm.activity.read"].Where(expected.Contains).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.crm.followups.view", "dhole.crm.followups.view-detail", "dhole.crm.followups.view-origin", "dhole.crm.followups.view-invitees", "dhole.crm.followups.view-history", "dhole.crm.followups.view-parent-activity" }, grants["crm.activity.read-all"].Where(expected.Contains).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.crm.followups.view", "dhole.crm.followups.view-detail", "dhole.crm.followups.view-origin", "dhole.crm.followups.view-invitees", "dhole.crm.followups.view-history", "dhole.crm.followups.view-parent-activity" }, grants["crm.account.read-all"].Where(expected.Contains).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.crm.followups.create", "dhole.crm.followups.edit-invitees" }, grants["crm.activity.create"].Where(expected.Contains).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.crm.followups.reschedule", "dhole.crm.followups.complete" }, grants["crm.activity.update"].Where(expected.Contains).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.crm.messaging.view-outbox", "dhole.crm.reminders.replay" }, grants["crm.reminder.replay"].Where(expected.Contains).ToArray());
        foreach (var code in new[] { "dhole.crm.messaging.view-outbox", "dhole.crm.reminders.replay" })
            CollectionAssert.AreEqual(new[] { "crm.reminder.replay" }, grants.Where(g => g.Value.Contains(code)).Select(g => g.Key).ToArray());
    }
}
