using Dhole.Auth.Application.Abstractions.Permissions;
using Dhole.Auth.Application.Permissions;
using Dhole.Auth.Persistence.Seed;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class OperationsTeamScopePolicyTests
{
    [TestMethod]
    public void OperationalTeamPlanningGrantsDoNotGrantAdministrativeOrCalendarEdit()
    {
        foreach (var department in new[] { "COORDINACION_ORIGEN", "TRANSITO", "PANAMA", "COSTA_RICA", "DESTINO_CR", "DESTINO_HN" })
        {
            var scopes = OperationsTeamScopePolicy.Scopes(department, false, "OPERATOR");
            foreach (var action in new[] { "dhole.operations.workflow.prepare", "dhole.operations.itinerary.save-draft",
                "dhole.operations.itinerary.edit-estimates", OperationsTeamScopePolicy.RouteLocationsResolveScope,
                "dhole.operations.consolidation-itineraries.link-case" })
                CollectionAssert.Contains(scopes, action);
            CollectionAssert.DoesNotContain(scopes, "operations.itinerary.configure");
            CollectionAssert.DoesNotContain(scopes, "dhole.operations.consolidation-itineraries.edit");
            if (department != "COORDINACION_ORIGEN")
                CollectionAssert.DoesNotContain(scopes, "operations.origin.update");
        }
        foreach (var department in new[] { "APERTURAS", "DOCUMENTACION", "FINANZAS", "INVENTARIOS" })
            CollectionAssert.DoesNotContain(OperationsTeamScopePolicy.Scopes(department, false, "OPERATOR"), "dhole.operations.itinerary.save-draft");
    }

    [TestMethod]
    public void DepartureScopeFollowsOperationalResponsibilityWithoutGeneralUpdate()
    {
        foreach (var role in new[] { "OPERATIONS_HEAD", "LOGISTICS_MANAGER", "ORIGIN_SUPERVISOR" })
        {
            var scopes = OperationsTeamScopePolicy.Scopes("COORDINACION_ORIGEN", true, role);
            CollectionAssert.Contains(scopes, "operations.origin.departure.confirm");
            CollectionAssert.DoesNotContain(scopes, "operations.origin.update");
        }
        CollectionAssert.Contains(OperationsTeamScopePolicy.Scopes("COORDINACION_ORIGEN", false), "operations.origin.departure.confirm");
        CollectionAssert.DoesNotContain(OperationsTeamScopePolicy.Scopes("DOCUMENTACION", false), "operations.origin.departure.confirm");
        CollectionAssert.DoesNotContain(OperationsTeamScopePolicy.Scopes("FINANZAS", false), "operations.origin.departure.confirm");
    }

    [TestMethod]
    public void RegionalMembershipReceivesOperationalTransitAndDestinationScopes()
    {
        var regional = OperationsTeamScopePolicy.Scopes("COORDINACION_ORIGEN", false, teamName: "Origen · Centroamérica");
        var other = OperationsTeamScopePolicy.Scopes("COORDINACION_ORIGEN", false, teamName: "Origen · FCL internacional");
        foreach (var scope in new[] { "operations.transit.update", "operations.destination.update", "operations.destination.cr", "operations.destination.bz" })
        {
            CollectionAssert.Contains(regional, scope);
            CollectionAssert.DoesNotContain(other, scope);
        }
        CollectionAssert.DoesNotContain(regional, "operations.destination.all");
        CollectionAssert.DoesNotContain(regional, "operations.destination.pa");
    }

    [TestMethod]
    public void ObsoleteOriginTransitDoesNotGrantOperationalRights()
    {
        Assert.IsEmpty(OperationsTeamScopePolicy.Scopes("COORDINACION_ORIGEN", false, "OPERATOR", "Origen · Tránsito"));
        CollectionAssert.Contains(OperationsTeamScopePolicy.Scopes("TRANSITO", false, "OPERATOR", "Tránsito"), "operations.transit.update");
        CollectionAssert.Contains(OperationsTeamScopePolicy.Scopes("COORDINACION_ORIGEN", true, "ORIGIN_SUPERVISOR", "Origen · Tránsito"), "operations.origin.read-all");
    }

    [TestMethod]
    public void RoadSupplierCoverageFollowsOriginMembershipOnly()
    {
        var user = Guid.NewGuid();
        var eligible = new HashSet<Guid> { user };
        var origin = new OperationsTeamScopePolicy.Membership(user, "COORDINACION_ORIGEN", false);
        var supervisor = new OperationsTeamScopePolicy.Membership(user, "COORDINACION_ORIGEN", true, "ORIGIN_SUPERVISOR");
        var docs = new OperationsTeamScopePolicy.Membership(user, "DOCUMENTACION", false);
        var target = OperationsTeamScopePolicy.RoadSupplierCoverageScope;
        Assert.IsTrue(OperationsTeamScopePolicy.Resolve([origin, docs], eligible).Contains(new(user, target)));
        Assert.IsTrue(OperationsTeamScopePolicy.Resolve([supervisor], eligible).Contains(new(user, target)));
        Assert.IsFalse(OperationsTeamScopePolicy.Resolve([docs], eligible).Contains(new(user, target)));
        Assert.IsEmpty(OperationsTeamScopePolicy.Resolve([origin], new HashSet<Guid>()));
        Assert.IsFalse(OperationsTeamScopePolicy.Resolve([origin], eligible).Any(g => g.ScopeCode.StartsWith("dhole.config.srm.") && g.ScopeCode != target));
    }

    [TestMethod]
    public void ConfigEndpointGrantsFollowExactOperationalResponsibilities()
    {
        var user = Guid.NewGuid();
        var eligible = new HashSet<Guid> { user };
        var origin = new OperationsTeamScopePolicy.Membership(user, "COORDINACION_ORIGEN", false);
        var destination = new OperationsTeamScopePolicy.Membership(user, "PANAMA", false);
        var head = new OperationsTeamScopePolicy.Membership(user, "APERTURAS", true, "OPERATIONS_HEAD");
        var docs = new OperationsTeamScopePolicy.Membership(user, "DOCUMENTACION", false);
        var a = OperationsTeamScopePolicy.Resolve([origin], eligible);
        Assert.IsTrue(a.Contains(new(user, OperationsTeamScopePolicy.TransitionRulesViewScope)));
        Assert.IsFalse(a.Contains(new(user, OperationsTeamScopePolicy.DestinationProfilesResolveScope)));
        var b = OperationsTeamScopePolicy.Resolve([destination], eligible);
        Assert.IsTrue(b.Contains(new(user, OperationsTeamScopePolicy.DestinationProfilesResolveScope)));
        Assert.IsTrue(b.Contains(new(user, OperationsTeamScopePolicy.RouteLocationsResolveScope)));
        var c = OperationsTeamScopePolicy.Resolve([head], eligible);
        Assert.IsTrue(c.Contains(new(user, OperationsTeamScopePolicy.RouteLocationsResolveScope)));
        Assert.IsTrue(c.Contains(new(user, OperationsTeamScopePolicy.DestinationProfilesResolveScope)));
        Assert.IsFalse(OperationsTeamScopePolicy.Resolve([docs], eligible).Any(g => g.ScopeCode.StartsWith("dhole.config.operations.")));
        Assert.IsEmpty(OperationsTeamScopePolicy.Resolve([origin, destination, head], new HashSet<Guid>()));
    }

    [TestMethod]
    public void AuditActorLookupFollowsAuditResponsibilityWithoutTeamAdministration()
    {
        var user = Guid.NewGuid();
        var eligible = new HashSet<Guid> { user };
        var supervisor = new OperationsTeamScopePolicy.Membership(user, "APERTURAS", true);
        var operatorOnly = new OperationsTeamScopePolicy.Membership(user, "APERTURAS", false);
        var grants = OperationsTeamScopePolicy.Resolve([supervisor], eligible);
        Assert.IsTrue(grants.Contains(new(user, "dhole.auth.operations-audit-actors.view")));
        Assert.IsFalse(grants.Contains(new(user, "dhole.auth.operations-directory.view")));
        Assert.IsFalse(grants.Contains(new(user, "dhole.auth.operations-eligibility.view")));
        Assert.IsFalse(OperationsTeamScopePolicy.Resolve([operatorOnly], eligible).Contains(new(user, "dhole.auth.operations-audit-actors.view")));
        Assert.IsEmpty(OperationsTeamScopePolicy.Resolve([], eligible));
    }

    [TestMethod]
    public void MembershipUnionAndRemovalDoNotConferAdministrativeScopes()
    {
        var user = Guid.NewGuid();
        var other = Guid.NewGuid();
        var eligible = new HashSet<Guid> { user };
        OperationsTeamScopePolicy.Membership[] memberships =
        [
            new(user, "APERTURAS", false),
            new(user, "COORDINACION_ORIGEN", true),
            new(user, "COORDINACION_ORIGEN", false),
            new(other, "APERTURAS", true)
        ];
        var all = OperationsTeamScopePolicy.Resolve(memberships, eligible);
        Assert.IsTrue(all.Contains(new(user, "operations.case.create")));
        Assert.IsTrue(all.Contains(new(user, "operations.origin.update")));
        Assert.IsTrue(all.Contains(new(user, "operations.audit.read")));
        Assert.IsFalse(all.Any(g => g.UserId == other || g.ScopeCode is "operations.team.manage" or "operations.finance.manage" or "operations.case.read-all"));
        var remaining = OperationsTeamScopePolicy.Resolve([memberships[0], memberships[2]], eligible);
        Assert.IsTrue(remaining.Contains(new(user, "operations.origin.update")));
        Assert.IsFalse(remaining.Contains(new(user, "operations.audit.read")));
        Assert.IsEmpty(OperationsTeamScopePolicy.Resolve([], eligible));
    }

    [TestMethod]
    public async Task DirectGlobalCaseReadSurvivesWithoutOperationalMembership()
    {
        var user = Guid.NewGuid();
        var direct = new[] { "operations.case.read", "operations.case.read-all" };
        var snapshot = await new EffectivePermissionService(new FakeRepo(new(user, true, false,
            [], direct, [], []))).GetAsync(user);
        CollectionAssert.Contains(snapshot.EffectiveScopes.ToArray(), "operations.case.read");
        CollectionAssert.Contains(snapshot.EffectiveScopes.ToArray(), "operations.case.read-all");
        CollectionAssert.DoesNotContain(snapshot.EffectiveScopes.ToArray(), "operations.case.edit-all");
        CollectionAssert.DoesNotContain(snapshot.EffectiveScopes.ToArray(), "operations.case.update");
        CollectionAssert.DoesNotContain(snapshot.EffectiveScopes.ToArray(), "operations.case.delete");
    }

    [TestMethod]
    public async Task EffectivePermissionsCombineIndependentGrantSources()
    {
        var user = Guid.NewGuid();
        var direct = new[] { "operations.case.read", "crm.account.read" };
        var role = new[] { "operations.document.manage" };
        var team = OperationsTeamScopePolicy.Scopes("COORDINACION_ORIGEN", false);
        var first = await new EffectivePermissionService(new FakeRepo(new(user, true, false,
            ["Operativo Logístico"], direct, role, team))).GetAsync(user);
        CollectionAssert.Contains(first.EffectiveScopes.ToArray(), "operations.origin.update");
        CollectionAssert.Contains(first.EffectiveScopes.ToArray(), "crm.account.read");
        var after = await new EffectivePermissionService(new FakeRepo(new(user, true, false,
            ["Operativo Logístico"], direct, role, []))).GetAsync(user);
        CollectionAssert.DoesNotContain(after.EffectiveScopes.ToArray(), "operations.origin.update");
        CollectionAssert.Contains(after.EffectiveScopes.ToArray(), "operations.case.read");
        CollectionAssert.Contains(after.EffectiveScopes.ToArray(), "operations.document.manage");
    }

    [TestMethod]
    [DataRow("Jefe Operaciones", false, true)]
    [DataRow("Supervisor Operaciones", false, true)]
    [DataRow("SuperUsuario", false, true)]
    [DataRow("SuperAdmin", false, true)]
    [DataRow("Operativo", true, false)]
    [DataRow("Supervisor Operativo", true, false)]
    public async Task UrgencyPermissionDependsOnTheActiveRole(string role, bool directGrant, bool expected)
    {
        const string urgency = "dhole.operations.cases.manage-urgency";
        var user = Guid.NewGuid();
        var permissions = await new EffectivePermissionService(new FakeRepo(new(user, true, false,
            [role], directGrant ? [urgency] : [], [], []))).GetAsync(user);
        Assert.AreEqual(expected, permissions.EffectiveScopes.Contains(urgency));
    }

    [TestMethod]
    public void CrossTeamResponsibilitiesAllowCreationWithoutUnrelatedWrites()
    {
        var user = Guid.NewGuid();
        var eligible = new HashSet<Guid> { user };
        var leader = OperationsTeamScopePolicy.Resolve([new(user, "APERTURAS", true, "OPERATIONS_HEAD")], eligible);
        Assert.IsTrue(leader.Contains(new(user, "operations.case.read-all")));
        Assert.IsTrue(leader.Contains(new(user, "operations.case.create")));
        CollectionAssert.Contains(OperationsTeamScopePolicy.Scopes("COORDINACION_ORIGEN", true, "LOGISTICS_MANAGER"), "operations.case.create");
        CollectionAssert.DoesNotContain(OperationsTeamScopePolicy.Scopes("COORDINACION_ORIGEN", true, "ORIGIN_SUPERVISOR"), "operations.case.create");
        CollectionAssert.DoesNotContain(OperationsTeamScopePolicy.Scopes("DOCUMENTACION", false), "operations.case.create");
        CollectionAssert.DoesNotContain(OperationsTeamScopePolicy.Scopes("APERTURAS", false, "LOGISTICS_MANAGER"), "operations.case.delete");
        Assert.IsFalse(leader.Contains(new(user, "operations.case.update")));
        Assert.IsFalse(leader.Contains(new(user, "operations.team.manage")));
        var origin = OperationsTeamScopePolicy.Resolve([new(user, "COORDINACION_ORIGEN", true, "ORIGIN_SUPERVISOR")], eligible);
        Assert.IsTrue(origin.Contains(new(user, "operations.origin.read-all")));
        Assert.IsFalse(origin.Contains(new(user, "operations.case.read-all")));
        Assert.IsEmpty(OperationsTeamScopePolicy.Resolve([new(user, "APERTURAS", true, "ORIGIN_SUPERVISOR")], eligible));
        Assert.IsEmpty(OperationsTeamScopePolicy.Resolve([new(user, "APERTURAS", true, "UNKNOWN")], eligible));
        Assert.IsFalse(OperationsTeamScopePolicy.Scopes("DOCUMENTACION", false).Contains("operations.case.read-all"));
        Assert.IsTrue(OperationsTeamScopePolicy.Scopes("TRANSITO", false).Contains("operations.realtime.read"));
    }

    [TestMethod]
    public void DepartmentScopesDoNotGrantTeamAdministrationOrDelete()
    {
        CollectionAssert.Contains(OperationsTeamScopePolicy.Scopes("TRANSITO", false), "operations.transit.manage");
        CollectionAssert.Contains(OperationsTeamScopePolicy.Scopes("TRANSITO", false), "operations.transit.update");
        CollectionAssert.DoesNotContain(OperationsTeamScopePolicy.Scopes("TRANSITO", false), "operations.destination.update");
        CollectionAssert.Contains(OperationsTeamScopePolicy.Scopes("PANAMA", false), "operations.panama.manage");
        CollectionAssert.Contains(OperationsTeamScopePolicy.Scopes("COSTA_RICA", false), "operations.costa-rica.manage");
        CollectionAssert.Contains(OperationsTeamScopePolicy.Scopes("COORDINACION_ORIGEN", false, teamName: "Origen · Centroamérica"), "operations.central-america.manage");
        CollectionAssert.Contains(OperationsTeamScopePolicy.Scopes("COORDINACION_ORIGEN", false, teamName: "Origen · FTL"), "operations.land.manage");
        CollectionAssert.DoesNotContain(OperationsTeamScopePolicy.Scopes("COORDINACION_ORIGEN", false), "operations.land.manage");
        CollectionAssert.Contains(OperationsTeamScopePolicy.Scopes("COORDINACION_ORIGEN", false, teamName: "Origen · FCL internacional"), "operations.land.manage");
        CollectionAssert.Contains(OperationsTeamScopePolicy.Scopes("COORDINACION_ORIGEN", false, teamName: "Origen · LCL y Aéreo internacional"), "operations.land.manage");
        CollectionAssert.DoesNotContain(OperationsTeamScopePolicy.Scopes("APERTURAS", true), "operations.case.delete");
        CollectionAssert.DoesNotContain(OperationsTeamScopePolicy.Scopes("APERTURAS", true), "operations.team.member.assign");
    }

    [TestMethod]
    public void RegionalOriginGrantsLandManagementAndRevokesItOnRemoval()
    {
        var user = Guid.NewGuid();
        var eligible = new HashSet<Guid> { user };
        var regional = new OperationsTeamScopePolicy.Membership(user, "COORDINACION_ORIGEN", false, "OPERATOR", "Origen · Centroamérica");
        var grants = OperationsTeamScopePolicy.Resolve([regional], eligible);
        Assert.IsTrue(grants.Contains(new(user, "operations.land.manage")));
        Assert.IsTrue(grants.Contains(new(user, "operations.central-america.manage")));
        Assert.IsFalse(grants.Contains(new(user, "operations.case.read-all")));
        Assert.IsFalse(grants.Contains(new(user, "operations.destination.all")));
        Assert.IsFalse(grants.Contains(new(user, "operations.team.manage")));
        Assert.IsEmpty(OperationsTeamScopePolicy.Resolve([], eligible));
        var ordinary = new OperationsTeamScopePolicy.Membership(user, "COORDINACION_ORIGEN", false, "OPERATOR");
        Assert.IsFalse(OperationsTeamScopePolicy.Resolve([ordinary], eligible).Contains(new(user, "operations.land.manage")));
    }

    [TestMethod]
    public void OpeningScopesDoNotGrantCommercialAccess()
    {
        var opening = OperationsTeamScopePolicy.Scopes("APERTURAS", false);
        foreach (var scope in new[] { "operations.pricing.quote.read", "operations.crm.account.select", "operations.crm.contact.read", "operations.catalog.cabys.read" })
        {
            CollectionAssert.Contains(opening, scope);
            CollectionAssert.Contains(OperationsTeamScopePolicy.Scopes("APERTURAS", true, "OPERATIONS_HEAD"), scope);
            if (scope == "operations.catalog.cabys.read")
                CollectionAssert.Contains(OperationsTeamScopePolicy.Scopes("DOCUMENTACION", false), scope);
            else
                CollectionAssert.DoesNotContain(OperationsTeamScopePolicy.Scopes("DOCUMENTACION", false), scope);
        }
        foreach (var scope in new[] { "pricing.rate.update", "pricing.rate.view", "pricing.workspace.access", "crm.account.read-all", "crm.contact.read", "operations.pricing.quote.link", "operations.quo.unlink", "operations.quo.replace", "pricing.idtra.search", "pricing.idtra.link" })
        {
            CollectionAssert.DoesNotContain(opening, scope);
            CollectionAssert.DoesNotContain(OperationsTeamScopePolicy.Scopes("APERTURAS", true, "OPERATIONS_HEAD"), scope);
        }
    }

    [TestMethod]
    public void DocumentaryCargoUsesNarrowCatalogAndEditPermissions()
    {
        var documentary = OperationsTeamScopePolicy.Scopes("DOCUMENTACION", false);
        CollectionAssert.Contains(documentary, "operations.catalog.cabys.read");
        CollectionAssert.Contains(documentary, "operations.cargo.edit");
        foreach (var scope in new[] { "pricing.rate.update", "pricing.rate.view", "pricing.workspace.access", "operations.pricing.quote.read", "operations.pricing.quote.link" })
            CollectionAssert.DoesNotContain(documentary, scope);
        CollectionAssert.DoesNotContain(OperationsTeamScopePolicy.Scopes("TRANSITO", false), "operations.cargo.edit");
    }

    [TestMethod]
    public void DestinationMembershipsGrantOnlyTheirOwnCountryAndRevokeOnRemoval()
    {
        var user = Guid.NewGuid();
        var eligible = new HashSet<Guid> { user };
        foreach (var (department, country) in new[] { ("PANAMA", "pa"), ("COSTA_RICA", "cr"), ("DESTINO_NI", "ni"), ("DESTINO_HN", "hn"), ("DESTINO_SV", "sv"), ("DESTINO_GT", "gt"), ("DESTINO_CO", "co"), ("DESTINO_CW", "cw") })
        {
            var grants = OperationsTeamScopePolicy.Resolve([new(user, department, false)], eligible);
            Assert.IsTrue(grants.Contains(new(user, "operations.destination.read")));
            Assert.IsTrue(grants.Contains(new(user, "operations.destination." + country)));
            Assert.IsTrue(grants.Contains(new(user, "operations.destination.update")));
            Assert.AreEqual(1, grants.Count(g => g.ScopeCode.StartsWith("operations.destination.") && g.ScopeCode != "operations.destination.read" && g.ScopeCode != "operations.destination.update"));
            Assert.IsFalse(grants.Contains(new(user, "operations.destination.all")));
            Assert.IsFalse(grants.Contains(new(user, "operations.finance.manage")));
        }
        Assert.IsEmpty(OperationsTeamScopePolicy.Resolve([], eligible));
    }

    [TestMethod]
    public void DocumentDeletePermissionBelongsToUploadCapableOperationalMembershipAndExplicitScopes()
    {
        foreach (var department in new[] { "APERTURAS", "DOCUMENTACION", "TRANSITO", "COORDINACION_ORIGEN", "PANAMA", "COSTA_RICA", "DESTINO_NI", "DESTINO_HN", "DESTINO_SV", "DESTINO_GT" })
        {
            var scopes = OperationsTeamScopePolicy.Scopes(department, false);
            CollectionAssert.Contains(scopes, "operations.document.upload");
            if (department == "DOCUMENTACION")
            {
                CollectionAssert.Contains(scopes, "operations.document.edit");
                CollectionAssert.Contains(scopes, "operations.document.delete");
            }
            else
            {
                CollectionAssert.DoesNotContain(scopes, "operations.document.edit");
                CollectionAssert.Contains(scopes, "operations.document.delete");
            }
            CollectionAssert.DoesNotContain(scopes, "reports.templates.view");
        }
        var user = Guid.NewGuid();
        var eligible = new HashSet<Guid> {user};
        var origin = new OperationsTeamScopePolicy.Membership(user, "COORDINACION_ORIGEN", false);
        var docs = new OperationsTeamScopePolicy.Membership(user, "DOCUMENTACION", false);
        var active = OperationsTeamScopePolicy.Resolve([origin, docs], eligible);
        Assert.IsTrue(active.Contains(new(user, "operations.document.delete")));
        Assert.IsTrue(OperationsTeamScopePolicy.Resolve([origin], eligible).Contains(new(user, "operations.document.delete")));
        Assert.IsFalse(OperationsTeamScopePolicy.Resolve([docs], new HashSet<Guid>()).Contains(new(user, "operations.document.delete")));
        Assert.IsFalse(active.Contains(new(user, "operations.case.delete")));
        Assert.IsFalse(active.Contains(new(user, "operations.case.read-all")));
        Assert.IsFalse(active.Contains(new(user, "operations.audit.read")));
        CollectionAssert.Contains(OperationsTeamScopePolicy.Scopes("FINANZAS", false), "operations.finance.manage");
        CollectionAssert.DoesNotContain(OperationsTeamScopePolicy.Scopes("FINANZAS", false), "operations.closure.financial.approve");
    }

    [TestMethod]
    public void CostValidationGrantsOnlyResponsibleAreasAndLeadership()
    {
        foreach (var department in new[] { "APERTURAS", "TRANSITO" })
        {
            CollectionAssert.Contains(OperationsTeamScopePolicy.Scopes(department, false), "operations.cost.read");
            CollectionAssert.DoesNotContain(OperationsTeamScopePolicy.Scopes(department, false), "operations.cost.validate");
        }
        foreach (var department in new[] { "COORDINACION_ORIGEN", "PANAMA", "COSTA_RICA", "DESTINO_NI", "DESTINO_HN", "DESTINO_SV", "DESTINO_GT" })
            CollectionAssert.Contains(OperationsTeamScopePolicy.Scopes(department, false), "operations.cost.validate");
    }

    [TestMethod]
    public void ClosureApprovalsAreIndependentAndRequireTheCorrespondingLeadership()
    {
        var ops = OperationsTeamScopePolicy.Scopes("APERTURAS", true, "OPERATIONS_HEAD");
        var finance = OperationsTeamScopePolicy.Scopes("FINANZAS", true, "FINANCE_HEAD");
        CollectionAssert.Contains(ops, "operations.closure.operational.approve");
        CollectionAssert.DoesNotContain(ops, "operations.closure.financial.approve");
        CollectionAssert.Contains(finance, "operations.closure.financial.approve");
        CollectionAssert.DoesNotContain(finance, "operations.closure.operational.approve");
        CollectionAssert.DoesNotContain(finance, "operations.case.read-all");
        CollectionAssert.DoesNotContain(finance, "pricing.rate.update");
        Assert.IsEmpty(OperationsTeamScopePolicy.Scopes("APERTURAS", true, "FINANCE_HEAD"));
        Assert.IsEmpty(OperationsTeamScopePolicy.Scopes("FINANZAS", true, "OPERATIONS_HEAD"));
    }

    [TestMethod]
    public void ConsolidationItineraryPermissionsSeparateReadAndManagement()
    {
        foreach (var department in new[] { "APERTURAS", "COORDINACION_ORIGEN", "DOCUMENTACION", "TRANSITO", "PANAMA", "COSTA_RICA", "DESTINO_NI", "DESTINO_HN", "DESTINO_SV", "DESTINO_GT", "DESTINO_CO", "DESTINO_CW" })
        {
            var scopes = OperationsTeamScopePolicy.Scopes(department, false);
            CollectionAssert.Contains(scopes, "operations.consolidation-itinerary.read");
            CollectionAssert.DoesNotContain(scopes, "operations.consolidation-itinerary.manage");
            CollectionAssert.DoesNotContain(scopes, "pricing.rate.update");
        }
        var head = OperationsTeamScopePolicy.Scopes("APERTURAS", true, "OPERATIONS_HEAD");
        CollectionAssert.Contains(head, "operations.consolidation-itinerary.read");
        CollectionAssert.Contains(head, "operations.consolidation-itinerary.manage");
        CollectionAssert.DoesNotContain(OperationsTeamScopePolicy.Scopes("COORDINACION_ORIGEN", true, "ORIGIN_SUPERVISOR"), "operations.consolidation-itinerary.manage");
        CollectionAssert.DoesNotContain(OperationsTeamScopePolicy.Scopes("FINANZAS", false), "operations.consolidation-itinerary.manage");
        CollectionAssert.DoesNotContain(OperationsTeamScopePolicy.Scopes("APERTURAS", true, "LOGISTICS_MANAGER"), "operations.consolidation-itinerary.manage");
        var user = Guid.NewGuid();
        var eligible = new HashSet<Guid> { user };
        Assert.IsTrue(OperationsTeamScopePolicy.Resolve([new(user, "APERTURAS", true, "OPERATIONS_HEAD")], eligible).Contains(new(user, "operations.consolidation-itinerary.manage")));
        Assert.IsEmpty(OperationsTeamScopePolicy.Resolve([], eligible));
    }

    [TestMethod]
    public void RegionalCrAndInventoryMembershipNeverGrantFullCountryOrFinance()
    {
        var regional=OperationsTeamScopePolicy.Scopes("DESTINO_CR",false);
        CollectionAssert.Contains(regional,"operations.destination.regional-cr");
        CollectionAssert.DoesNotContain(regional,"operations.destination.cr");
        CollectionAssert.DoesNotContain(regional,"operations.destination.pa");
        CollectionAssert.DoesNotContain(regional,"operations.finance.manage");
        var inventory=OperationsTeamScopePolicy.Scopes("INVENTARIOS",false);
        CollectionAssert.Contains(inventory,"operations.inventory.write");
        CollectionAssert.DoesNotContain(inventory,"operations.inventory.reconcile");
        Assert.IsFalse(inventory.Any(s=>s.StartsWith("operations.destination.")));
        CollectionAssert.Contains(OperationsTeamScopePolicy.Scopes("INVENTARIOS",true),"operations.inventory.reconcile");
        Assert.IsEmpty(OperationsTeamScopePolicy.Scopes("INVENTARIOS",true,"OPERATIONS_HEAD"));
    }

    [TestMethod]
    public void OperationalQuoteScopesFollowOpeningAndLeadershipOnly()
    {
        foreach (var scope in new[] { "dhole.pricing.operations-quotes.search", "dhole.pricing.operations-quotes.view-consolidations", "dhole.pricing.operations-quotes.view-detail" })
        {
            CollectionAssert.Contains(OperationsTeamScopePolicy.Scopes("APERTURAS", false), scope);
            CollectionAssert.Contains(OperationsTeamScopePolicy.Scopes("APERTURAS", true, "OPERATIONS_HEAD"), scope);
            CollectionAssert.Contains(OperationsTeamScopePolicy.Scopes("COORDINACION_ORIGEN", true, "LOGISTICS_MANAGER"), scope);
            CollectionAssert.DoesNotContain(OperationsTeamScopePolicy.Scopes("DOCUMENTACION", false), scope);
            CollectionAssert.DoesNotContain(OperationsTeamScopePolicy.Scopes("FINANZAS", false), scope);
        }
    }

    [TestMethod]
    public void GeneralCaseEditIsDerivedFromOperationalMembershipWithoutOpeningOrAssignmentAuthority()
    {
        const string scope = "operations.case.edit-general";
        var user = Guid.NewGuid();
        var eligible = new HashSet<Guid> { user };
        foreach (var department in new[] { "APERTURAS", "COORDINACION_ORIGEN", "TRANSITO", "PANAMA", "COSTA_RICA", "DESTINO_NI", "DESTINO_HN", "DESTINO_SV", "DESTINO_GT", "DESTINO_CO", "DESTINO_CW", "DESTINO_CR" })
        {
            CollectionAssert.Contains(OperationsTeamScopePolicy.Scopes(department, false, "OPERATOR"), scope);
            CollectionAssert.Contains(OperationsTeamScopePolicy.Scopes(department, true, "TEAM_SUPERVISOR"), scope);
            CollectionAssert.DoesNotContain(OperationsTeamScopePolicy.Scopes(department, true, "TEAM_SUPERVISOR"), "operations.assignment.manage");
        }
        foreach (var department in new[] { "DOCUMENTACION", "FINANZAS", "INVENTARIOS" })
            CollectionAssert.DoesNotContain(OperationsTeamScopePolicy.Scopes(department, false, "OPERATOR"), scope);
        foreach (var role in new[] { "OPERATIONS_HEAD", "LOGISTICS_MANAGER" })
        {
            var scopes = OperationsTeamScopePolicy.Scopes("APERTURAS", true, role);
            CollectionAssert.Contains(scopes, scope);
            CollectionAssert.DoesNotContain(scopes, "operations.case.update");
            CollectionAssert.DoesNotContain(scopes, "operations.assignment.manage");
            CollectionAssert.DoesNotContain(scopes, "operations.team.manage");
        }
        var member = new OperationsTeamScopePolicy.Membership(user, "COORDINACION_ORIGEN", true, "ORIGIN_SUPERVISOR");
        Assert.IsTrue(OperationsTeamScopePolicy.Resolve([member], eligible).Contains(new(user, scope)));
        Assert.IsFalse(OperationsTeamScopePolicy.Resolve([], eligible).Contains(new(user, scope)));
        Assert.IsFalse(OperationsTeamScopePolicy.Resolve([member], new HashSet<Guid>()).Contains(new(user, scope)));
    }

    private sealed class FakeRepo(UserPermissionData data) : IAuthPermissionReadRepository
    {
        public Task<UserPermissionData?> GetUserPermissionDataAsync(Guid userId, CancellationToken cancellationToken = default)
            => Task.FromResult<UserPermissionData?>(data);
        public Task<IReadOnlyCollection<string>> GetAllActiveScopeCodesAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyCollection<string>>([]);
    }
    [TestMethod]
    public void DocumentationGrantsDocumentReviewButNotOperationalCostRead()
    {
        var scopes = OperationsTeamScopePolicy.Scopes("DOCUMENTACION", false);
        CollectionAssert.Contains(scopes, "operations.document.validate");
        CollectionAssert.Contains(scopes, "dhole.operations.documents.review");
        CollectionAssert.DoesNotContain(scopes, "operations.cost.read");
        CollectionAssert.DoesNotContain(scopes, "dhole.operations.costs.view");
    }
    [DataRow("LOGISTICS_MANAGER")]
    [DataRow("OPERATIONS_HEAD")]
    [TestMethod]
    public void DocumentationLeadershipRetainsDocumentActionGrants(string role)
    {
        var scopes = OperationsTeamScopePolicy.Scopes("DOCUMENTACION", true, role);
        CollectionAssert.Contains(scopes, "operations.document.manage");
        CollectionAssert.Contains(scopes, "operations.document.edit");
        CollectionAssert.Contains(scopes, "operations.document.delete");
        CollectionAssert.Contains(scopes, "dhole.operations.documents.create");
        CollectionAssert.Contains(scopes, "dhole.operations.documents.review");
        CollectionAssert.Contains(scopes, "dhole.reports.templates.render-preview");
    }
}
