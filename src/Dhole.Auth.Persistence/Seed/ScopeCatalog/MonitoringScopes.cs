namespace Dhole.Auth.Persistence.Seed;

internal static class MonitoringScopes
{
    public static IReadOnlyCollection<ScopeSeedDefinition> All =>
        [
            ScopeCatalog.Create(
                "monitoring.services.view",
                "Ver monitoreo de servicios",
                "Permite consultar el estado, latencia y disponibilidad de los servicios Dhole."
            ),
            ScopeCatalog.Create("dhole.gateway.monitoring.status.view", "Gateway · Consultar estado de servicios", "Autoriza exclusivamente la operación de monitoreo indicada."),
            ScopeCatalog.Create("dhole.gateway.monitoring.subscriptions.view", "Gateway · Consultar suscripción propia", "Autoriza exclusivamente la operación de monitoreo indicada."),
            ScopeCatalog.Create("dhole.gateway.monitoring.subscriptions.edit", "Gateway · Cambiar suscripción propia", "Autoriza exclusivamente la operación de monitoreo indicada."),
            ScopeCatalog.Create("dhole.gateway.operations.realtime-ticket.create", "Gateway · Emitir ticket de conexión Operations", "Autoriza POST /api/operations/realtime/ticket; conserva las restricciones del servicio propietario."),
            ScopeCatalog.Create("dhole.gateway.operations.realtime-events.view", "Gateway · Consultar eventos de recuperación Operations", "Autoriza GET /api/operations/realtime/events; conserva las restricciones del servicio propietario."),
        ];
}
