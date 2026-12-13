using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class CrmGranularCommercialScopeTests
{
    [TestMethod]
    public void Endpoint_grants_preserve_legacy_read_and_write_boundaries()
    {
        var assembly = typeof(DatabaseSeeder).Assembly;
        var migration = assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants")!.GetValue(null)!;
        var catalog = assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var codes = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).ToArray();
        CollectionAssert.AreEquivalent(new[] { "dhole.crm.accounts.view-filter-options", "dhole.crm.accounts.view-labels", "dhole.crm.accounts.view-detail", "dhole.crm.accounts.view-change-history", "dhole.crm.accounts.view-assignments", "dhole.crm.accounts.view-assigned-executive", "dhole.crm.accounts.view-assigned-executives", "dhole.crm.accounts.view-quote-delivery-preference", "dhole.crm.accounts.view-business-activities" }, grants["crm.account.read"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.crm.accounts.view-filter-options", "dhole.crm.accounts.view-labels", "dhole.crm.accounts.view-detail", "dhole.crm.accounts.view-change-history", "dhole.crm.accounts.view-assignments", "dhole.crm.accounts.view-assigned-executive", "dhole.crm.accounts.view-assigned-executives", "dhole.crm.accounts.view-quote-delivery-preference", "dhole.crm.accounts.view-business-activities" }, grants["crm.account.read-all"].Where(s => s.StartsWith("dhole.crm.accounts.", StringComparison.Ordinal)).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.crm.accounts.edit-logo", "dhole.crm.accounts.edit-quote-delivery-preference", "dhole.crm.accounts.create-business-activity" }, grants["crm.account.update"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.crm.contacts.view-by-account", "dhole.crm.contacts.view-operations", "dhole.crm.contacts.view-detail", "dhole.crm.contacts.view-linked-accounts", "dhole.crm.contacts.view-preferences", "dhole.crm.contacts.view-consents" }, grants["crm.contact.read"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.crm.contacts.edit-role-flags", "dhole.crm.contacts.link-account", "dhole.crm.contacts.edit-preferences" }, grants["crm.contact.update"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.crm.opportunities.view-detail", "dhole.crm.opportunities.view-stage-history", "dhole.crm.opportunities.view-contacts", "dhole.crm.opportunities.view-negotiations" }, grants["crm.opportunity.read"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.crm.opportunities.view-detail", "dhole.crm.opportunities.view-stage-history", "dhole.crm.opportunities.view-contacts", "dhole.crm.opportunities.view-negotiations" }, grants["crm.opportunity.read-all"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.crm.opportunities.move-stage", "dhole.crm.opportunities.add-contact", "dhole.crm.opportunities.create-negotiation" }, grants["crm.opportunity.update"]);
        var migrated = new[] { "crm.account.read", "crm.account.read-all", "crm.account.update", "crm.contact.read", "crm.contact.update", "crm.opportunity.read", "crm.opportunity.read-all", "crm.opportunity.update" }.SelectMany(k => grants[k]).Where(s => s.StartsWith("dhole.crm.accounts.", StringComparison.Ordinal) || s.StartsWith("dhole.crm.contacts.", StringComparison.Ordinal) || s.StartsWith("dhole.crm.opportunities.", StringComparison.Ordinal)).Distinct().ToArray();
        Assert.AreEqual(28, migrated.Length);
        foreach (var code in migrated) Assert.AreEqual(1, codes.Count(c => c == code));
        Assert.IsFalse(grants["crm.account.read"].Contains("dhole.crm.accounts.edit-logo"));
        Assert.IsFalse(grants["crm.opportunity.read-all"].Contains("dhole.crm.opportunities.move-stage"));
    }
}
