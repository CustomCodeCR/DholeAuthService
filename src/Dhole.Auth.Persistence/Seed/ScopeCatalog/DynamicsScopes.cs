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
        ScopeCatalog.Create("dhole.dynamics.metadata.view", "Dynamics · Consultar metadatos", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.metadata.view-diff", "Dynamics · Consultar diferencias", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.metadata.view-policies", "Dynamics · Consultar políticas", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.metadata.refresh", "Dynamics · Actualizar metadatos", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.metadata.set-entity-enabled", "Dynamics · Habilitar entidad", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.metadata.edit-field-policy", "Dynamics · Editar política de campo", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.metadata.view-schedule", "Dynamics · Consultar programación de metadatos", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.metadata.edit-schedule", "Dynamics · Editar programación de metadatos", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.templates.view", "Dynamics · Consultar plantillas", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.templates.view-detail", "Dynamics · Consultar detalle de plantilla", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.templates.create-version", "Dynamics · Crear versión de plantilla", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.templates.preview-version", "Dynamics · Previsualizar versión", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.templates.activate", "Dynamics · Activar plantilla", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.templates.export", "Dynamics · Exportar plantilla", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.templates.import", "Dynamics · Importar plantilla", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.references.view", "Dynamics · Consultar referencia", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.jobs.view", "Dynamics · Consultar trabajos", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.jobs.view-detail", "Dynamics · Consultar detalle de trabajo", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.sync.view", "Dynamics · Consultar sincronización", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.sync.view-checkpoints", "Dynamics · Consultar checkpoints", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.jobs.view-stats", "Dynamics · Consultar estadísticas", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.job-alerts.view", "Dynamics · Consultar alertas", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.job-retention.view", "Dynamics · Consultar retención", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.metadata.view-choices", "Dynamics · Consultar opciones de campo", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.metadata.refresh-alternate-keys", "Dynamics · Actualizar claves alternativas", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.metadata.create-alternate-key", "Dynamics · Crear clave alternativa", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.metadata.bulk-enable-fields", "Dynamics · Habilitar campos en bloque", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.metadata.prepare-quote-integration", "Dynamics · Preparar integración de cotizaciones", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.references.upsert", "Dynamics · Guardar referencia", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.allowed-actions.view", "Dynamics · Consultar acciones permitidas", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.allowed-actions.upsert", "Dynamics · Guardar acción permitida", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.allowed-actions.set-enabled", "Dynamics · Habilitar acción", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.jobs.view-realtime", "Dynamics · Consultar estado realtime de trabajo", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.jobs.enqueue", "Dynamics · Encolar trabajo", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.jobs.replay", "Dynamics · Reprocesar trabajo", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.sync.edit", "Dynamics · Editar sincronización", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.job-retention.edit", "Dynamics · Editar retención", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.job-alerts.acknowledge", "Dynamics · Confirmar alerta", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.job-audit.export", "Dynamics · Exportar auditoría de trabajos", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.saved-queries.view", "Dynamics · Consultar consultas guardadas", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.saved-queries.upsert", "Dynamics · Guardar consulta", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.saved-queries.set-enabled", "Dynamics · Cambiar estado de consulta", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.integration-keys.view", "Dynamics · Consultar claves de integración", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.integration-keys.create", "Dynamics · Emitir clave de integración", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.integration-keys.edit-access", "Dynamics · Modificar acceso de clave", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.integration-keys.revoke", "Dynamics · Revocar clave de integración", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.crud-keys.view", "Dynamics · Consultar claves CRUD", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.crud-keys.create", "Dynamics · Emitir clave CRUD", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.crud-keys.rebind", "Dynamics · Vincular clave CRUD", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.crud-keys.revoke", "Dynamics · Revocar clave CRUD", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.legacy-migration.view-inventory", "Dynamics · Consultar inventario de migración", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.legacy-migration.view-preview", "Dynamics · Previsualizar migración", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.legacy-migration.view-history", "Dynamics · Consultar historial de migración", "Autoriza únicamente la acción administrativa indicada."),
        ScopeCatalog.Create("dhole.dynamics.legacy-migration.import", "Dynamics · Importar migración", "Autoriza únicamente la acción administrativa indicada."),
    ];
}
