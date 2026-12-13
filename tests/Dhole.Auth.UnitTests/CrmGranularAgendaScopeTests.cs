using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class CrmGranularAgendaScopeTests
{
    [TestMethod]
    public void New_endpoint_grants_exist_and_preserve_read_write_boundaries()
    {
        var assembly = typeof(DatabaseSeeder).Assembly;
        var migration = assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants")!.GetValue(null)!;
        var catalog = assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var codes = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).ToArray();
        string[] expected = ["dhole.crm.leads.view", "dhole.crm.leads.view-assigned-executives", "dhole.crm.leads.view-detail", "dhole.crm.leads.view-change-history", "dhole.crm.leads.view-opportunities", "dhole.crm.leads.view-quotes", "dhole.crm.lead-contacts.view", "dhole.crm.lead-addresses.view", "dhole.crm.lead-contacts.create", "dhole.crm.lead-contacts.edit", "dhole.crm.lead-contacts.delete", "dhole.crm.lead-addresses.create", "dhole.crm.lead-addresses.edit", "dhole.crm.activities.view", "dhole.crm.activities.view-bitacora", "dhole.crm.activities.view-detail", "dhole.crm.activities.view-notes", "dhole.crm.activities.view-commitments", "dhole.crm.activities.view-participants", "dhole.crm.activities.view-report", "dhole.crm.calendar.view-labels", "dhole.crm.activities.edit", "dhole.crm.activities.edit-details", "dhole.crm.activities.complete", "dhole.crm.activities.reschedule", "dhole.crm.activities.cancel", "dhole.crm.activities.create-note", "dhole.crm.activities.create-note-commitments", "dhole.crm.activities.add-participant", "dhole.crm.activities.remove-participant", "dhole.crm.calendar.view-users", "dhole.crm.calendar.view-invitees"];
        foreach (var code in expected) Assert.AreEqual(1, codes.Count(c => c == code));
        foreach (var code in expected) Assert.IsTrue(grants.Values.Any(v => v.Contains(code)), code);
        CollectionAssert.AreEquivalent(new[] { "dhole.crm.activities.edit", "dhole.crm.activities.edit-details", "dhole.crm.activities.complete", "dhole.crm.activities.reschedule", "dhole.crm.activities.cancel", "dhole.crm.activities.create-note", "dhole.crm.activities.create-note-commitments", "dhole.crm.activities.add-participant", "dhole.crm.activities.remove-participant", "dhole.crm.followups.reschedule", "dhole.crm.followups.complete" }, grants["crm.activity.update"]);
        Assert.IsFalse(grants["crm.activity.read"].Contains("dhole.crm.activities.complete"));
        Assert.IsFalse(grants["crm.lead.read"].Contains("dhole.crm.lead-contacts.delete"));
    }
}
