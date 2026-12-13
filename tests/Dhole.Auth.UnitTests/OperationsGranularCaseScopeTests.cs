using Dhole.Auth.Persistence.Seed;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class OperationsGranularCaseScopeTests
{
    [TestMethod]
    public void Endpoint_grants_follow_membership_and_do_not_cross_department_boundaries()
    {
        var user = Guid.NewGuid();
        var eligible = new HashSet<Guid> { user };
        var opening = new OperationsTeamScopePolicy.Membership(user, "APERTURAS", false);
        var origin = new OperationsTeamScopePolicy.Membership(user, "COORDINACION_ORIGEN", false);
        var docs = new OperationsTeamScopePolicy.Membership(user, "DOCUMENTACION", false);
        var grants = OperationsTeamScopePolicy.Resolve([opening, origin], eligible);
        var afterRemoval = OperationsTeamScopePolicy.Resolve([opening], eligible);
        var documents = OperationsTeamScopePolicy.Resolve([docs], eligible);
        Assert.IsTrue(grants.Contains(new(user, "dhole.operations.cases.view-contacts")));
        Assert.IsTrue(grants.Contains(new(user, "dhole.operations.cases.view-detail")));
        Assert.IsTrue(grants.Contains(new(user, "dhole.operations.cases.view-extraction-jobs")));
        Assert.IsTrue(grants.Contains(new(user, "dhole.operations.dashboard.view")));
        Assert.IsTrue(grants.Contains(new(user, "dhole.operations.cases.view-tabs")));
        Assert.IsTrue(grants.Contains(new(user, "dhole.operations.cases.view-tabs-v2")));
        Assert.IsTrue(grants.Contains(new(user, "dhole.operations.cases.view-workspace")));
        Assert.IsTrue(grants.Contains(new(user, "dhole.operations.apertures.view-completeness")));
        Assert.IsTrue(grants.Contains(new(user, "dhole.operations.apertures.view-draft")));
        Assert.IsTrue(grants.Contains(new(user, "dhole.operations.apertures.view-create-context")));
        Assert.IsTrue(grants.Contains(new(user, "dhole.operations.aperture-drafts.view")));
        Assert.IsTrue(grants.Contains(new(user, "dhole.operations.aperture-drafts.save")));
        Assert.IsTrue(grants.Contains(new(user, "dhole.operations.aperture-drafts.delete")));
        Assert.IsTrue(grants.Contains(new(user, "dhole.operations.costs.view")));
        Assert.IsTrue(grants.Contains(new(user, "dhole.operations.costs.view-origin")));
        Assert.IsTrue(grants.Contains(new(user, "dhole.operations.origin.confirm-weight")));
        Assert.IsTrue(grants.Contains(new(user, "dhole.operations.origin.edit-planning")));
        Assert.IsTrue(grants.Contains(new(user, "dhole.operations.origin.edit-progress")));
        Assert.IsTrue(grants.Contains(new(user, "dhole.operations.origin.view-profile")));
        Assert.IsTrue(grants.Contains(new(user, "dhole.operations.origin.view-transition-checklist")));
        Assert.IsFalse(afterRemoval.Contains(new(user, "dhole.operations.origin.edit-planning")));
        Assert.IsFalse(afterRemoval.Contains(new(user, "dhole.operations.origin.confirm-weight")));
        Assert.IsFalse(documents.Contains(new(user, "dhole.operations.aperture-drafts.save")));
        Assert.IsFalse(documents.Contains(new(user, "dhole.operations.origin.edit-progress")));
        Assert.IsTrue(documents.Contains(new(user, "dhole.operations.cases.view-detail")));
        Assert.IsEmpty(OperationsTeamScopePolicy.Resolve([], eligible));
        Assert.IsEmpty(OperationsTeamScopePolicy.Resolve([opening, origin], new HashSet<Guid>()));
    }
}
