namespace Dhole.Auth.Persistence.Seed;

internal static class AuditLogsScopes
{
    public static IReadOnlyCollection<ScopeSeedDefinition> All =>
        [
            ScopeCatalog.Create(
                "auditlogs.events.view",
                "Ver auditoría",
                "Permite consultar eventos de auditoría del sistema."
            ),
            ScopeCatalog.Create(
                "auditlogs.events.export",
                "Exportar auditoría",
                "Permite exportar eventos de auditoría para revisión o cumplimiento."
            ),
            ScopeCatalog.Create(
                "auditlogs.entity-history.view",
                "Ver historial de entidad",
                "Permite consultar el historial de auditoría de una entidad específica."
            ),
            ScopeCatalog.Create(
                "auditlogs.user-history.view",
                "Ver historial de usuario",
                "Permite consultar el historial de auditoría de un usuario específico."
            ),
            ScopeCatalog.Create("dhole.auditlogs.events.view", "Auditoría · Consultar listado", "Autoriza exclusivamente la consulta indicada; conserva las restricciones existentes."),
            ScopeCatalog.Create("dhole.auditlogs.events.view-summary", "Auditoría · Consultar resumen", "Autoriza exclusivamente la consulta indicada; conserva las restricciones existentes."),
            ScopeCatalog.Create("dhole.auditlogs.events.view-detail", "Auditoría · Consultar detalle", "Autoriza exclusivamente la consulta indicada; conserva las restricciones existentes."),
            ScopeCatalog.Create("dhole.auditlogs.entity-history.view", "Auditoría · Consultar historial de entidad", "Autoriza exclusivamente la consulta indicada; conserva las restricciones existentes."),
            ScopeCatalog.Create("dhole.auditlogs.user-history.view", "Auditoría · Consultar historial de usuario", "Autoriza exclusivamente la consulta indicada; conserva las restricciones existentes."),
            ScopeCatalog.Create("dhole.auditlogs.correlation-history.view", "Auditoría · Consultar historial de correlación", "Autoriza exclusivamente la consulta indicada; conserva las restricciones existentes."),
            ScopeCatalog.Create("dhole.auditlogs.pricing-rate-history.view", "Auditoría · Consultar historial de cotización", "Autoriza exclusivamente la consulta indicada; conserva las restricciones existentes."),
        ];
}
