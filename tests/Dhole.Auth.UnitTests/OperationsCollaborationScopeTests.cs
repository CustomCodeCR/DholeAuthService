using Dhole.Auth.Persistence.Seed;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class OperationsCollaborationScopeTests
{
    [TestMethod]
    public void InternalLogReusesRegisteredScopesForOperationalMemberships()
    {
        foreach (var department in new[] { "APERTURAS", "COORDINACION_ORIGEN", "TRANSITO", "PANAMA", "COSTA_RICA", "DESTINO_GT", "DESTINO_CR", "DOCUMENTACION", "FINANZAS", "INVENTARIOS" })
        {
            var scopes = OperationsTeamScopePolicy.Scopes(department, false);
            CollectionAssert.Contains(scopes, "operations.internal-note.read");
            CollectionAssert.Contains(scopes, "operations.internal-note.create");
            Assert.AreEqual(1, scopes.Count(s => s == "operations.internal-note.read"));
        }
        foreach (var department in new[] { "DOCUMENTACION", "FINANZAS", "INVENTARIOS" })
        {
            var scopes = OperationsTeamScopePolicy.Scopes(department, false);
            CollectionAssert.DoesNotContain(scopes, "operations.case.read-all");
            CollectionAssert.DoesNotContain(scopes, OperationsScopes.CaseEditGeneral);
        }
        Assert.IsEmpty(OperationsTeamScopePolicy.Scopes("UNKNOWN", false));
        CollectionAssert.Contains(OperationsTeamScopePolicy.Scopes("APERTURAS", true, "OPERATIONS_HEAD"), "operations.internal-note.create");
    }
    [TestMethod]
    public void Existing_team_grants_migrate_without_document_review_escalation()
    {
        var user = Guid.NewGuid();
        var eligible = new HashSet<Guid> { user };
        var origin = new OperationsTeamScopePolicy.Membership(user, "COORDINACION_ORIGEN", false);
        var grants = OperationsTeamScopePolicy.Resolve([origin], eligible);
        Assert.IsTrue(grants.Contains(new(user, "dhole.operations.collaboration.view")));
        Assert.IsTrue(grants.Contains(new(user, "dhole.operations.collaboration.edit-customer-status")));
        Assert.IsTrue(grants.Contains(new(user, "dhole.operations.documents.create")));
        Assert.IsTrue(grants.Contains(new(user, "dhole.operations.road-documents.edit-draft")));
        Assert.IsFalse(grants.Contains(new(user, "dhole.operations.documents.review")));
        Assert.IsEmpty(OperationsTeamScopePolicy.Resolve([], eligible));
        var field = typeof(OperationsTeamScopePolicy).GetField("ConfigEndpointGrants", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!;
        var mappings = ((string Source, string Target)[])field.GetValue(null)!;
        foreach (var scope in new[] { "dhole.operations.collaboration.edit-customer-status", "dhole.operations.collaboration.view", "dhole.operations.collaboration.create-note", "dhole.operations.collaboration.create-attachment", "dhole.operations.collaboration.create-instruction", "dhole.operations.collaboration.create-followup", "dhole.operations.collaboration.create-task", "dhole.operations.collaboration.edit-task", "dhole.operations.collaboration.delete-task", "dhole.operations.collaboration.complete-task", "dhole.operations.documents.view", "dhole.operations.documents.create", "dhole.operations.documents.review", "dhole.operations.road-documents.view-reference", "dhole.operations.road-documents.view-draft", "dhole.operations.road-documents.view-preview", "dhole.operations.road-documents.edit-draft", "dhole.operations.road-documents.analyze", "dhole.operations.road-documents.view-manifest", "dhole.operations.documents.create-legacy", "dhole.operations.documents.create-extraction", "dhole.operations.customer-notifications.view", "dhole.operations.customer-notifications.send" })
            Assert.AreEqual(1, mappings.Count(x => x.Target == scope), scope);
    }
}
