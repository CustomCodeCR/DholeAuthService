using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;
using Dhole.Auth.Domain.Shared;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class OperationsScopeCatalogTests
{
    [TestMethod]
    public void EveryOperationsPermissionIsVisibleInTheSpanishAuthCatalog()
    {
        var catalog = typeof(DatabaseSeeder).Assembly.GetType(
            "Dhole.Auth.Persistence.Seed.AuthScopeCatalog", throwOnError: true)!;
        var definitions = (IEnumerable)catalog
            .GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!
            .GetValue(null)!;
        var allScopes = definitions.Cast<object>().Select(x => new
        {
            Code = (string)x.GetType().GetProperty("Code")!.GetValue(x)!,
            Name = (string)x.GetType().GetProperty("Name")!.GetValue(x)!
        }).ToArray();
        var financialDetail = allScopes.Single(x => x.Code == AuthConstants.Scopes.ViewOperationsQuoteFinancialDetail);
        Assert.AreEqual("Visualizar detalle financiero de QUO", financialDetail.Name);
        CollectionAssert.DoesNotContain(OperationsTeamScopePolicy.Scopes("FINANZAS", true), financialDetail.Code);
        var scopes = allScopes.Where(x => x.Code.StartsWith("operations.", StringComparison.Ordinal)).ToArray();

        Assert.AreEqual(74, scopes.Length, "Every Operations backend scope must appear in Auth.");
        foreach (var code in new[] { "operations.itinerary.configure", "operations.transit.update", "operations.destination.us",
            "operations.consolidation-itinerary.read", "operations.consolidation-itinerary.manage" })
            CollectionAssert.Contains(scopes.Select(x => x.Code).ToArray(), code);
        foreach (var code in new[] { "operations.inventory.read", "operations.inventory.write", "operations.inventory.reconcile", "operations.destination.regional-cr" })
            CollectionAssert.Contains(scopes.Select(x => x.Code).ToArray(), code);
        CollectionAssert.Contains(scopes.Select(x => x.Code).ToArray(), "operations.workflow.transfer");
        foreach (var code in new[] { "operations.document.upload", "operations.document.edit",
            "operations.document.validate", "operations.document.delete" })
            CollectionAssert.Contains(scopes.Select(x => x.Code).ToArray(), code);
        foreach (var code in new[] { "operations.transit.read", "operations.destination.read",
            "operations.destination.cr", "operations.destination.pa", "operations.destination.ni", "operations.destination.hn", "operations.destination.sv", "operations.destination.gt", "operations.destination.bz", "operations.destination.co", "operations.destination.cw", "operations.destination.all" })
            CollectionAssert.Contains(scopes.Select(x => x.Code).ToArray(), code);
        Assert.IsTrue(scopes.All(x => x.Name.StartsWith("Operaciones · ", StringComparison.Ordinal)),
            "Operations permissions must have discoverable Spanish labels.");
        CollectionAssert.Contains(scopes.Select(x => x.Code).ToArray(), "operations.team.manage");
        CollectionAssert.Contains(scopes.Select(x => x.Code).ToArray(), "operations.aperture.validation.assign");
        CollectionAssert.Contains(scopes.Select(x => x.Code).ToArray(), "operations.aperture.validation.review");
        CollectionAssert.Contains(scopes.Select(x => x.Code).ToArray(), "operations.audit.read");
        CollectionAssert.Contains(scopes.Select(x => x.Code).ToArray(), "operations.case.update");
        CollectionAssert.Contains(scopes.Select(x => x.Code).ToArray(), "operations.case.edit-general");
        CollectionAssert.Contains(scopes.Select(x => x.Code).ToArray(), OperationsRolePolicy.GlobalCaseEditScope);
        CollectionAssert.Contains(scopes.Select(x => x.Code).ToArray(), OperationsRolePolicy.CancelCaseScope);
        CollectionAssert.Contains(scopes.Select(x => x.Code).ToArray(), OperationsRolePolicy.ChangeDivisionScope);
        CollectionAssert.Contains(scopes.Select(x => x.Code).ToArray(), OperationsRolePolicy.ChangeAccountScope);
        CollectionAssert.AreEquivalent(new[] { "SuperAdmin", "SuperUsuario", "SuperUser", "Jefe Operaciones", "Jefe de Operaciones", "Supervisor Operaciones", "Supervisor Operativo", "Gerente Logistica", "Gerente de Logística", "Gerente Logística", "Gerencia Logística" }, OperationsRolePolicy.CustomerChangeRoles);
        Assert.IsFalse(OperationsRolePolicy.CustomerChangeRoles.Contains(OperationsRolePolicy.Operator));
        CollectionAssert.AreEquivalent(new[] { "SuperAdmin", "SuperUsuario", "SuperUser", "Jefe Operaciones", "Jefe de Operaciones", "Supervisor Operaciones", "Supervisor Operativo" }, OperationsRolePolicy.CancelCaseRoles);
        CollectionAssert.Contains(scopes.Select(x => x.Code).ToArray(), "operations.aperture.update");
        CollectionAssert.Contains(scopes.Select(x => x.Code).ToArray(), "operations.origin.update");
        CollectionAssert.Contains(scopes.Select(x => x.Code).ToArray(), "operations.origin.read-all");
        CollectionAssert.Contains(scopes.Select(x => x.Code).ToArray(), "operations.cost.read");
        CollectionAssert.Contains(scopes.Select(x => x.Code).ToArray(), "operations.cost.validate");
        CollectionAssert.Contains(scopes.Select(x => x.Code).ToArray(), "operations.finance.manage");
        CollectionAssert.Contains(scopes.Select(x => x.Code).ToArray(), "operations.pricing.quote.read");
        CollectionAssert.Contains(scopes.Select(x => x.Code).ToArray(), "operations.pricing.quote.link");
        CollectionAssert.Contains(scopes.Select(x => x.Code).ToArray(), "operations.quo.unlink");
        CollectionAssert.Contains(scopes.Select(x => x.Code).ToArray(), "operations.quo.replace");
        CollectionAssert.Contains(scopes.Select(x => x.Code).ToArray(), "operations.crm.account.select");
        CollectionAssert.Contains(scopes.Select(x => x.Code).ToArray(), "operations.crm.contact.read");
        CollectionAssert.Contains(scopes.Select(x => x.Code).ToArray(), "operations.catalog.cabys.read");
        CollectionAssert.Contains(scopes.Select(x => x.Code).ToArray(), "operations.cargo.edit");
        Assert.AreEqual(scopes.Length, scopes.Select(x => x.Code).Distinct(StringComparer.Ordinal).Count());
    }

    [TestMethod]
    public void RoleDirectoryOnlyContainsApprovedLogisticsAndLeadershipRoles()
    {
        CollectionAssert.AreEquivalent(
            new[] { "Supervisor Operaciones", "Jefe Operaciones", "Operativo", "Gerente Logistica", "Operativo Logístico", "Operativo Logisitico", "Operativo Logistico", "Supervisor Operativo", "Gerencia Logística", "Jefe de Operaciones", "Supervisor Origen" },
            OperationsRolePolicy.AssignmentEligible);
        CollectionAssert.AreEquivalent(new[] { "Supervisor Operaciones", "Jefe Operaciones", "Operativo", "Gerente Logistica" }, OperationsRolePolicy.BusinessRoles);
        Assert.IsFalse(OperationsRolePolicy.AssignmentEligible.Contains("Operador Logístico"));
        Assert.IsFalse(OperationsRolePolicy.AssignmentEligible.Contains("SuperUsuario"));
    }

    [TestMethod]
    public void StartupRetiresOnlyTheSevenUnrequestedRoles()
    {
        CollectionAssert.AreEquivalent(
            new[] {
                "Dynamics", "Dynamics Seguridad",
                "Operaciones · Administrador de equipos",
                "Operaciones · Validador de Aperturas",
                "Operaciones · Coordinación Origen",
                "Vendedor Jefe", "Vendedor Supervisor",
            },
            OperationsRolePolicy.DeprecatedAutoCreated);
        var seeder = typeof(DatabaseSeeder);
        Assert.IsNotNull(seeder.GetMethod("RetireUnrequestedAutoCreatedRolesAsync",
            BindingFlags.NonPublic | BindingFlags.Instance));
        Assert.IsNull(seeder.GetMethod("EnsureOperationsRolesAsync",
            BindingFlags.NonPublic | BindingFlags.Instance));
        Assert.IsNull(seeder.GetMethod("EnsureDynamicsAdministrationRolesAsync",
            BindingFlags.NonPublic | BindingFlags.Instance));
    }
}
