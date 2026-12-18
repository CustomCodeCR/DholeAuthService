using Dhole.Auth.Persistence.Seed;
namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class OperationsGlobalRoleScopeTests
{
    [TestMethod]
    public void GlobalLeadershipGrantsAreExplicitAndDoNotIncludeAdministrativePrivileges()
    {
        CollectionAssert.AreEquivalent(new[] { "Jefe Operaciones", "Jefe de Operaciones", "Supervisor Operaciones", "Supervisor Operativo" },
            OperationsRolePolicy.GlobalCaseRoles);
        var grants = OperationsRolePolicy.GlobalCaseScopes();
        foreach (var scope in new[] { "operations.case.edit-all", "operations.case.read", "operations.case.update",
            "operations.case.edit-general", "operations.assignment.manage", "operations.origin.update",
            "operations.transit.update", "operations.destination.all", "operations.destination.update",
            "operations.document.manage", "operations.itinerary.configure", "operations.realtime.read",
            "dhole.operations.collaboration.edit-customer-status", "dhole.operations.itinerary.confirm-actuals" })
            CollectionAssert.Contains(grants, scope);
        foreach (var scope in new[] { "operations.case.delete", "operations.team.manage", "operations.team.member.assign",
            "operations.finance.manage", "operations.closure.financial.approve", "operations.pricing.quote.link",
            "pricing.idtra.link", "operations.inventory.write" })
            CollectionAssert.DoesNotContain(grants, scope);
        Assert.IsFalse(OperationsRolePolicy.GlobalCaseRoles.Contains("Supervisor Origen"));
        Assert.IsFalse(OperationsRolePolicy.GlobalCaseRoles.Contains("Operativo"));
    }
}
