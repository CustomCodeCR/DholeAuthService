namespace Dhole.Auth.Persistence.Seed;

/// <summary>
/// Explicit, separately assignable Dynamics administration permissions.
/// DholeAuth stores these in auth.scopes and issues them in signed JWT "scopes".
/// </summary>
internal static class DynamicsScopes
{
    public const string Admin = "dynamics.admin";
    public const string SecurityAdmin = "dynamics.security.admin";

    public const string AdministratorRole = "Dynamics";
    public const string SecurityAdministratorRole = "Dynamics Seguridad";

    public static IReadOnlyCollection<ScopeSeedDefinition> All =>
    [
        ScopeCatalog.Create(
            Admin,
            "Dynamics 365 - Administrar conexiones",
            "Permite registrar, consultar, actualizar, probar y rotar las credenciales de conexión de Microsoft Dataverse."
        ),
        ScopeCatalog.Create(
            SecurityAdmin,
            "Dynamics 365 - Administrar seguridad",
            "Permite administrar las aplicaciones cliente, los grants y las políticas de seguridad de Dynamics."
        ),
        ScopeCatalog.Create("dhole.dynamics.connections.view", "Dynamics · Consultar conexiones", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.connections.upsert", "Dynamics · Crear o actualizar conexión", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.connections.rotate-secret", "Dynamics · Rotar secreto de conexión", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.connections.test", "Dynamics · Probar conexión", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.legacy-connections.view", "Dynamics · Consultar conexiones (compatibilidad)", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.legacy-connections.upsert", "Dynamics · Guardar conexión (compatibilidad)", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.legacy-connections.rotate-secret", "Dynamics · Rotar secreto (compatibilidad)", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.console.view-overview", "Dynamics · Consultar resumen", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.console.view-jobs", "Dynamics · Consultar trabajos", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.console.view-audit", "Dynamics · Consultar auditoría", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.console.view-observations", "Dynamics · Consultar observaciones", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.console.view-schedules", "Dynamics · Consultar programaciones", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.console.view-diagnostics", "Dynamics · Consultar diagnósticos", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.clients.view", "Dynamics · Consultar clientes técnicos", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.clients.register", "Dynamics · Registrar cliente técnico", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.grants.view", "Dynamics · Consultar grants", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.grants.upsert", "Dynamics · Guardar grant", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.records.search", "Dynamics · Buscar registros", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.records.view-detail", "Dynamics · Consultar detalle de registro", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.records.create", "Dynamics · Crear registro", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.records.edit", "Dynamics · Editar registro", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.records.delete", "Dynamics · Eliminar registro", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.event-automations.view", "Dynamics · Consultar automatizaciones", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.event-automations.upsert", "Dynamics · Guardar automatización", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.event-automations.view-pricing-fields", "Dynamics · Consultar campos de Pricing", "Autoriza únicamente la acción administrativa indicada."),
    ];
}
