namespace Dhole.Auth.Persistence.Seed;

/// <summary>
/// Exact role names authorized to populate the Operations team membership pool.
/// A role alone never grants team scopes; global case role grants are separate.
/// </summary>
public static class OperationsRolePolicy
{
    public const string Operator = "Operativo Logístico";
    public const string Supervisor = "Supervisor Operativo";
    // Auth contains older manually created roles with the spelling "Logisitico".
    // These exact legacy aliases refer to the same approved logistics operator role;
    // no other department, Dynamics, sales or generic admin roles are admitted.
    public const string OperatorLegacyTypo = "Operativo Logisitico";
    public const string OperatorWithoutAccent = "Operativo Logistico";
    public static readonly string[] BusinessRoles = ["Supervisor Operaciones", "Jefe Operaciones", "Operativo", "Gerente Logistica"];
    public static readonly string[] AssignmentEligible =
        [.. BusinessRoles, Operator, OperatorLegacyTypo, OperatorWithoutAccent, Supervisor, "Gerencia Logística", "Jefe de Operaciones", "Supervisor Origen"];

    // Exact existing Auth business-role aliases; never infer authority from a team
    // supervisor flag or from a similarly named role.
    public const string CancelCaseScope = "operations.cases.cancel";
    public static readonly string[] CancelCaseRoles =
        ["SuperAdmin", "SuperUsuario", "SuperUser", "Jefe Operaciones", "Jefe de Operaciones", "Supervisor Operaciones", Supervisor];

    public const string ChangeDivisionScope = "operations.case.change-division";
    public const string ChangeAccountScope = "operations.case.change-account";
    public static readonly string[] CustomerChangeRoles =
        [.. CancelCaseRoles, "Gerente Logistica", "Gerente de Logística", "Gerente Logística", "Gerencia Logística"];

    public const string GlobalCaseEditScope = "operations.case.edit-all";
    public static readonly string[] GlobalCaseRoles =
        ["Jefe Operaciones", "Jefe de Operaciones", "Supervisor Operaciones", Supervisor];

    public static string[] GlobalCaseScopes()
    {
        string[] actions = [
            GlobalCaseEditScope, "operations.case.read", "operations.case.read-all",
            "operations.case.update", "operations.case.edit-general", "operations.assignment.manage",
            "operations.team.read", "operations.aperture.update", "operations.aperture.validation.assign",
            "operations.aperture.validation.review", "operations.origin.read", "operations.origin.update",
            "operations.origin.departure.confirm", "operations.transit.read", "operations.transit.update",
            "operations.transit.manage", "operations.destination.read", "operations.destination.update",
            "operations.destination.all", "operations.panama.manage", "operations.costa-rica.manage",
            "operations.central-america.manage", "operations.land.manage", "operations.workflow.transfer",
            "operations.document.manage", "operations.document.upload", "operations.document.edit",
            "operations.document.validate", "operations.document.delete", "operations.internal-note.read",
            "operations.internal-note.create", "operations.itinerary.configure",
            "operations.consolidation-itinerary.read", "operations.consolidation-itinerary.manage",
            "operations.realtime.read", "operations.audit.read", "operations.crm.account.select",
            "operations.crm.contact.read", "operations.catalog.cabys.read", "operations.pricing.quote.read"
        ];
        return actions.Concat(OperationsTeamScopePolicy.ConfigEndpointGrants
            .Where(g => actions.Contains(g.Source, StringComparer.Ordinal))
            .Select(g => g.Target)).Distinct(StringComparer.Ordinal).ToArray();
    }

    // Only these seven formerly auto-seeded roles may be retired.
    // Keep their scopes and all other manually configured roles unchanged.
    public static readonly string[] DeprecatedAutoCreated =
    [
        "Dynamics",
        "Dynamics Seguridad",
        "Operaciones · Administrador de equipos",
        "Operaciones · Validador de Aperturas",
        "Operaciones · Coordinación Origen",
        "Vendedor Jefe",
        "Vendedor Supervisor"
    ];
}
