namespace Dhole.Auth.Persistence.Seed;

/// <summary>Allowlisted operational scopes derived from active memberships. Roles
/// are validated independently of the caller's supplied scope claims.</summary>
public static class OperationsTeamScopePolicy
{
    public const string RoadSupplierCoverageScope = "dhole.config.srm.operations-road-supplier-coverage.view";

    public const string DestinationProfilesResolveScope = "dhole.config.operations.destination-profiles.resolve";
    public const string RouteLocationsResolveScope = "dhole.config.operations.route-locations.resolve";
    public const string TransitionRulesViewScope = "dhole.config.operations.transition-rules.view";
    // Keep these permissions in the authoritative team projection, never as direct grants.
    internal static readonly (string Source, string Target)[] ConfigEndpointGrants =
    [
        ("operations.pricing.quote.read", "dhole.pricing.operations-quotes.search"),
        ("operations.pricing.quote.read", "dhole.pricing.operations-quotes.view-consolidations"),
        ("operations.pricing.quote.read", "dhole.pricing.operations-quotes.view-detail"),
        ("operations.catalog.cabys.read", "dhole.pricing.cabys.search"),
        ("operations.catalog.cabys.read", "dhole.config.catalog-items.select"),
        ("operations.origin.read", RoadSupplierCoverageScope),
        ("operations.destination.read", DestinationProfilesResolveScope),
        ("operations.itinerary.configure", RouteLocationsResolveScope),
        ("operations.origin.read", TransitionRulesViewScope),
        ("operations.audit.read", "dhole.auth.operations-audit-actors.view"),
        ("operations.case.read", "dhole.operations.cases.view-contacts"),
        ("operations.case.read", "dhole.operations.cases.view-detail"),
        ("operations.case.read", "dhole.operations.cases.view-extraction-jobs"),
        ("operations.case.read", "dhole.operations.dashboard.view"),
        ("operations.case.read", "dhole.operations.cases.view-tabs"),
        ("operations.case.read", "dhole.operations.cases.view-tabs-v2"),
        ("operations.case.read", "dhole.operations.cases.view-workspace"),
        ("operations.case.read", "dhole.operations.apertures.view-completeness"),
        ("operations.case.read", "dhole.operations.apertures.view-draft"),
        ("operations.case.create", "dhole.operations.apertures.view-create-context"),
        ("operations.case.create", "dhole.operations.aperture-drafts.view"),
        ("operations.case.create", "dhole.operations.aperture-drafts.save"),
        ("operations.case.create", "dhole.operations.aperture-drafts.delete"),
        ("operations.cost.validate", "dhole.pricing.costs.select-operational"),
        ("operations.cost.read", "dhole.operations.costs.view"),
        ("operations.cost.read", "dhole.operations.costs.view-origin"),
        ("operations.origin.update", "dhole.operations.origin.confirm-weight"),
        ("operations.origin.update", "dhole.operations.origin.edit-planning"),
        ("operations.origin.update", "dhole.operations.origin.edit-progress"),
        ("operations.origin.read", "dhole.operations.origin.view-profile"),
        ("operations.origin.read", "dhole.operations.origin.view-transition-checklist"),
        ("operations.case.read", "dhole.operations.collaboration.view"),
        ("operations.case.read", "dhole.operations.collaboration.edit-customer-status"),
        ("operations.case.read", "dhole.operations.collaboration.create-note"),
        ("operations.case.read", "dhole.operations.collaboration.create-attachment"),
        ("operations.case.read", "dhole.operations.collaboration.create-instruction"),
        ("operations.case.read", "dhole.operations.collaboration.create-followup"),
        ("operations.case.read", "dhole.operations.collaboration.create-task"),
        ("operations.case.read", "dhole.operations.collaboration.edit-task"),
        ("operations.case.read", "dhole.operations.collaboration.delete-task"),
        ("operations.case.read", "dhole.operations.collaboration.complete-task"),
        ("operations.case.read", "dhole.operations.documents.view"),
        ("operations.document.upload", "dhole.operations.documents.create"),
        ("operations.document.upload", "dhole.reports.templates.render-preview"),
        ("operations.document.validate", "dhole.operations.documents.review"),
        ("operations.case.read", "dhole.operations.road-documents.view-reference"),
        ("operations.case.read", "dhole.operations.road-documents.view-draft"),
        ("operations.case.read", "dhole.operations.road-documents.view-preview"),
        ("operations.document.upload", "dhole.operations.road-documents.edit-draft"),
        ("operations.document.upload", "dhole.operations.road-documents.analyze"),
        ("operations.consolidation-itinerary.read", "dhole.operations.road-documents.view-manifest"),
        ("operations.document.manage", "dhole.operations.documents.create-legacy"),
        ("operations.document.manage", "dhole.operations.documents.create-extraction"),
        ("operations.case.read", "dhole.operations.customer-notifications.view"),
        ("operations.case.read", "dhole.operations.customer-notifications.send"),
        ("operations.origin.read", "dhole.operations.transit.view-tracking"),
        ("operations.transit.read", "dhole.operations.transit.view-tracking"),
        ("operations.transit.manage", "dhole.operations.transit.view-tracking"),
        ("operations.origin.update", "dhole.operations.transit.create-observation"),
        ("operations.origin.update", "dhole.operations.transit.confirm-arrival"),
        ("operations.transit.update", "dhole.operations.transit.create-observation"),
        ("operations.transit.update", "dhole.operations.transit.review-origin"),
        ("operations.transit.update", "dhole.operations.transit.confirm-arrival"),
        ("operations.transit.update", "dhole.operations.transit.handoff"),
        ("operations.transit.update", "dhole.operations.itinerary.edit-estimates"),
        ("operations.transit.update", "dhole.operations.itinerary.confirm-actuals"),
        // Panama can execute its own verified road continuation only; Operations enforces the assigned stage.
        ("operations.panama.manage", "dhole.operations.transit.view-tracking"),
        ("operations.panama.manage", "dhole.operations.transit.create-observation"),
        ("operations.panama.manage", "dhole.operations.itinerary.edit-estimates"),
        ("operations.panama.manage", "dhole.operations.itinerary.confirm-actuals"),
        ("operations.case.read", "dhole.operations.itinerary.view"),
        ("operations.case.read", "dhole.storage.operations-documents.create"),
        ("operations.case.read", "dhole.storage.operations-documents.view-registration"),
        ("operations.case.read", "dhole.storage.operations-documents.download"),
        ("operations.case.read", "dhole.operations.document-access.check-upload"),
        ("operations.case.read", "dhole.operations.document-access.check-read"),
        ("operations.closure.financial.approve", "dhole.storage.operations-documents.download"),
        ("operations.closure.financial.approve", "dhole.operations.document-access.check-read"),
        ("operations.itinerary.configure", "dhole.operations.itinerary.save-draft"),
        ("operations.itinerary.configure", "dhole.operations.workflow.prepare"),
        ("operations.consolidation-itinerary.read", "dhole.operations.consolidation-itineraries.view"),
        ("operations.consolidation-itinerary.read", "dhole.operations.consolidation-itineraries.view-cases"),
        ("operations.consolidation-itinerary.manage", "dhole.operations.consolidation-itineraries.create"),
        ("operations.consolidation-itinerary.manage", "dhole.operations.consolidation-itineraries.edit"),
        ("operations.consolidation-itinerary.manage", "dhole.operations.consolidation-itineraries.link-case"),
        ("operations.workflow.transfer", "dhole.operations.origin.transfer"),
        ("operations.destination.update", "dhole.operations.itinerary.save-destination-draft"),
        ("operations.destination.update", "dhole.operations.itinerary.complete-destination"),
        ("operations.document.manage", "dhole.operations.workflow.complete-documentation")
    ];

    public static bool Supports(string department) =>
        department is "APERTURAS" or "COORDINACION_ORIGEN" or "DOCUMENTACION" or "TRANSITO" or "PANAMA" or "COSTA_RICA" or "DESTINO_NI" or "DESTINO_HN" or "DESTINO_SV" or "DESTINO_GT" or "DESTINO_CO" or "DESTINO_CW" or "DESTINO_CR" or "INVENTARIOS" or "FINANZAS";

    public static bool SupportsMembership(Membership member) =>
        Supports(member.DepartmentCode) && (member.RoleCode switch
        {
            "FINANCE_HEAD" => member.DepartmentCode == "FINANZAS",
            null or "OPERATOR" or "TEAM_SUPERVISOR" => true,
            "LOGISTICS_MANAGER" or "OPERATIONS_HEAD" => member.DepartmentCode is not ("FINANZAS" or "INVENTARIOS" or "DESTINO_CR"),
            "ORIGIN_SUPERVISOR" => member.DepartmentCode == "COORDINACION_ORIGEN",
            _ => false
        });

    public static string[] Scopes(string department, bool supervisor, string? roleCode = null, string? teamName = null)
    {
        // This obsolete technical Origin pool must not grant Origin operator rights.
        // Preserve existing transversal leadership independently of operational coverage.
        if (department == "COORDINACION_ORIGEN" &&
            (string.Equals(teamName, "Origen · Tránsito", StringComparison.OrdinalIgnoreCase) ||
             string.Equals(teamName, "Tránsito · Origen", StringComparison.OrdinalIgnoreCase)) &&
            roleCode is not ("LOGISTICS_MANAGER" or "OPERATIONS_HEAD" or "ORIGIN_SUPERVISOR"))
            return [];
        var original = BaseScopes(department, supervisor, roleCode, teamName);
        // Active Documentation membership grants complete documentary management
        // of authorized files, including explicit soft deletion. It does not grant
        // global case edits or audit access; the Operations/Storage resource checks
        // still apply to every action. Removal from the team revokes these grants.
        if (original.Length > 0 && department == "DOCUMENTACION")
            original = [.. original, "operations.document.manage", "operations.document.upload", "operations.document.edit",
                "operations.document.validate", "operations.document.delete"];
        // Existing upload-capable operational memberships can remove documents from
        // authorized cases; do not grant review, extraction, audit, or global case access.
        if (original.Contains("operations.document.upload", StringComparer.Ordinal))
            original = [.. original, "operations.document.delete"];
        // General case edits are distinct from aperture updates. Active operational members
        // receive just the action grant; Operations verifies the case, company, current
        // assignment or leadership on every write. Finance/inventory/documentary access
        // alone never permits altering the execution route.
        if (original.Length > 0 && (department is "APERTURAS" or "COORDINACION_ORIGEN" or "TRANSITO" or
            "PANAMA" or "COSTA_RICA" or "DESTINO_NI" or "DESTINO_HN" or "DESTINO_SV" or "DESTINO_GT" or
            "DESTINO_CO" or "DESTINO_CW" or "DESTINO_CR" || roleCode is "LOGISTICS_MANAGER" or "OPERATIONS_HEAD"))
            original = [.. original, OperationsScopes.CaseEditGeneral];
        // Reuse the registered internal-note scopes; private Origin access remains independently enforced.
        if (original.Length > 0 && (department is "APERTURAS" or "COORDINACION_ORIGEN" or "TRANSITO" or "PANAMA" or "COSTA_RICA" or "DESTINO_NI" or "DESTINO_HN" or "DESTINO_SV" or "DESTINO_GT" or "DESTINO_CO" or "DESTINO_CW" or "DESTINO_CR" || roleCode is "LOGISTICS_MANAGER" or "OPERATIONS_HEAD"))
            original = [.. original, "operations.internal-note.read", "operations.internal-note.create"];
        // Planning belongs to active operational teams, not to administrative roles.
        // Only the narrow itinerary commands and catalog resolution are granted; actuals,
        // foreign stage access and calendar create/edit keep their independent permissions.
        if (original.Contains("operations.origin.update") || original.Contains("operations.transit.update") ||
            original.Contains("operations.destination.update"))
            original = [.. original, RouteLocationsResolveScope,
                "dhole.operations.workflow.prepare", "dhole.operations.itinerary.save-draft",
                "dhole.operations.itinerary.edit-estimates", "dhole.operations.consolidation-itineraries.link-case"];
        return original.Concat(ConfigEndpointGrants.Where(g => original.Contains(g.Source, StringComparer.Ordinal)).Select(g => g.Target)).Distinct(StringComparer.Ordinal).ToArray();
    }

    private static string[] BaseScopes(string department, bool supervisor, string? roleCode, string? teamName)
    {
        if (!SupportsMembership(new(Guid.Empty, department, supervisor, roleCode))) return [];
        if(department=="INVENTARIOS")
        {
            string[] inventory=["operations.case.read","operations.inventory.read","operations.inventory.write","operations.crm.account.select","operations.realtime.read"];
            return roleCode=="TEAM_SUPERVISOR" || roleCode is null && supervisor
                ? [..inventory,"operations.inventory.reconcile","operations.audit.read"] : inventory;
        }
        if(department=="DESTINO_CR")
        {
            string[] regional=["operations.case.read","operations.destination.read","operations.destination.update","operations.destination.regional-cr","operations.realtime.read","operations.document.upload"];
            return roleCode=="TEAM_SUPERVISOR" || roleCode is null && supervisor ? [..regional,"operations.audit.read"] : regional;
        }
        if (department == "FINANZAS")
        {
            // Financial data remains subject to Operations case visibility; only the
            // finance head can perform the independent approval, never a rate write.
            return roleCode == "FINANCE_HEAD"
                ? ["operations.case.read", "operations.cost.read", "operations.finance.manage", "operations.realtime.read", "operations.closure.financial.approve"]
                : ["operations.case.read", "operations.cost.read", "operations.finance.manage", "operations.realtime.read"];
        }
        if (roleCode is "LOGISTICS_MANAGER" or "OPERATIONS_HEAD")
            return ["operations.case.read", "operations.origin.read", "operations.origin.departure.confirm", OperationsScopes.ConsolidationItineraryRead, "operations.cost.read", "operations.cost.validate", "operations.case.read-all", "operations.destination.read", "operations.destination.all", "operations.case.create", "operations.realtime.read", "operations.pricing.quote.read", "operations.crm.account.select", "operations.crm.contact.read", "operations.catalog.cabys.read", .. (roleCode == "OPERATIONS_HEAD" ? new[] { OperationsScopes.ConsolidationItineraryManage, "operations.closure.operational.approve", "operations.itinerary.configure", "operations.transit.read" } : Array.Empty<string>())];
        if (roleCode == "ORIGIN_SUPERVISOR")
            return ["operations.case.read", "operations.origin.departure.confirm", OperationsScopes.ConsolidationItineraryRead, "operations.cost.read", "operations.cost.validate", "operations.origin.read", "operations.origin.read-all", "operations.realtime.read", "operations.document.upload", "operations.catalog.cabys.read"];
        string[] scopes = department switch
        {
            "APERTURAS" => ["operations.case.read", "operations.case.create", "operations.case.update",
                "operations.aperture.update", "operations.aperture.validation.review", "operations.realtime.read", "operations.pricing.quote.read", "operations.crm.account.select", "operations.crm.contact.read", "operations.catalog.cabys.read"],
            "COORDINACION_ORIGEN" => ["operations.case.read", "operations.origin.read", "operations.origin.update",
                "operations.origin.departure.confirm", "operations.internal-note.read",
                "operations.internal-note.create", "operations.document.manage", "operations.realtime.read", "operations.catalog.cabys.read"],
            "DOCUMENTACION" => ["operations.case.read", "operations.document.manage", "operations.document.validate", "operations.cargo.edit", "operations.realtime.read", "operations.catalog.cabys.read"],
            "TRANSITO" => ["operations.case.read", "operations.transit.manage", "operations.transit.read", "operations.transit.update", "operations.realtime.read"],
            "PANAMA" => ["operations.case.read", "operations.panama.manage", "operations.destination.read", "operations.destination.update", "operations.destination.pa", "operations.realtime.read"],
            "COSTA_RICA" => ["operations.case.read", "operations.costa-rica.manage", "operations.destination.read", "operations.destination.update", "operations.destination.cr", "operations.realtime.read"],
            "DESTINO_NI" => ["operations.case.read", "operations.destination.read", "operations.destination.update", "operations.destination.ni", "operations.realtime.read"],
            "DESTINO_HN" => ["operations.case.read", "operations.destination.read", "operations.destination.update", "operations.destination.hn", "operations.realtime.read"],
            "DESTINO_SV" => ["operations.case.read", "operations.destination.read", "operations.destination.update", "operations.destination.sv", "operations.realtime.read"],
            "DESTINO_GT" => ["operations.case.read", "operations.destination.read", "operations.destination.update", "operations.destination.gt", "operations.realtime.read"],
            "DESTINO_CO" => ["operations.case.read", "operations.destination.read", "operations.destination.update", "operations.destination.co", "operations.realtime.read"],
            "DESTINO_CW" => ["operations.case.read", "operations.destination.read", "operations.destination.update", "operations.destination.cw", "operations.realtime.read"],
            _ => []
        };
        scopes = department == "DOCUMENTACION"
            ? [.. scopes, OperationsScopes.ConsolidationItineraryRead, "operations.document.upload"]
            : [.. scopes, OperationsScopes.ConsolidationItineraryRead, "operations.cost.read", "operations.document.upload"];
        if (department is "COORDINACION_ORIGEN" or "PANAMA" or "COSTA_RICA" or "DESTINO_NI" or "DESTINO_HN" or "DESTINO_SV" or "DESTINO_GT" or "DESTINO_CO" or "DESTINO_CW")
            scopes = [.. scopes, "operations.cost.validate"];
        if (department == "COORDINACION_ORIGEN")
        {
            if (teamName == "Origen · Centroamérica") scopes = [.. scopes, "operations.central-america.manage", "operations.land.manage", "operations.transit.manage", "operations.transit.read", "operations.transit.update", "operations.destination.read", "operations.destination.update", "operations.destination.cr", "operations.destination.gt", "operations.destination.sv", "operations.destination.hn", "operations.destination.ni", "operations.destination.bz", "operations.destination.regional-cr", "operations.document.upload"];
            if (teamName is "Origen · Transporte terrestre" or "Origen · FTL" or "Origen · LTL" or "Origen · FCL internacional" or "Origen · LCL y Aéreo internacional") scopes = [.. scopes, "operations.land.manage"];
        }
        return (roleCode == "TEAM_SUPERVISOR" || (roleCode is null && supervisor))
            ? [.. scopes, "operations.audit.read"] : scopes;
    }

    public sealed record Membership(Guid UserId, string DepartmentCode, bool IsSupervisor, string? RoleCode = null, string? TeamName = null);
    public sealed record Grant(Guid UserId, string ScopeCode);

    public static HashSet<Grant> Resolve(IEnumerable<Membership> memberships, IReadOnlySet<Guid> eligibleUsers)
        => memberships.Where(m => eligibleUsers.Contains(m.UserId) && SupportsMembership(m))
            .SelectMany(m => Scopes(m.DepartmentCode, m.IsSupervisor, m.RoleCode, m.TeamName).Select(code => new Grant(m.UserId, code)))
            .ToHashSet();
}
