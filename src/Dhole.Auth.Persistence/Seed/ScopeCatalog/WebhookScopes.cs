namespace Dhole.Auth.Persistence.Seed;

internal static class WebhookScopes
{
    public const string Read = "integrations.webhooks.read";
    public const string Manage = "integrations.webhooks.manage";
    public static IReadOnlyCollection<ScopeSeedDefinition> All =>
    [
        ScopeCatalog.Create(Read, "Integraciones · Webhooks · Consultar",
            "Permite consultar suscripciones y metadatos de recepción y procesamiento de webhooks, sin credenciales, payloads ni permiso para activar la recepción pública."),
        ScopeCatalog.Create(Manage, "Integraciones · Webhooks · Gestionar",
            "Permite crear y editar borradores OAuth deshabilitados junto con el permiso de consulta. Permiso legacy conservado temporalmente para migración.") ,
        ScopeCatalog.Create("dhole.integrations.webhooks.status.view", "Integraciones · Consultar estado de recepción", "Autoriza únicamente esta acción; conserva los controles de seguridad del servicio."),
        ScopeCatalog.Create("dhole.integrations.webhooks.subscriptions.view", "Integraciones · Consultar suscripciones", "Autoriza únicamente esta acción; conserva los controles de seguridad del servicio."),
        ScopeCatalog.Create("dhole.integrations.webhooks.receipts.view", "Integraciones · Consultar historial de recepciones", "Autoriza únicamente esta acción; conserva los controles de seguridad del servicio."),
        ScopeCatalog.Create("dhole.integrations.carriers.status.view", "Integraciones · Consultar estado de naviera", "Autoriza únicamente esta acción; conserva los controles de seguridad del servicio."),
        ScopeCatalog.Create("dhole.integrations.webhooks.subscriptions.create", "Integraciones · Crear borrador de suscripción", "Autoriza únicamente esta acción; conserva los controles de seguridad del servicio."),
        ScopeCatalog.Create("dhole.integrations.webhooks.subscriptions.edit", "Integraciones · Editar borrador de suscripción", "Autoriza únicamente esta acción; conserva los controles de seguridad del servicio."),
        ScopeCatalog.Create("dhole.integrations.webhooks.oauth.credentials.issue", "Integraciones · Emitir o rotar credenciales OAuth", "Autoriza únicamente esta acción; conserva los controles de seguridad del servicio."),
        ScopeCatalog.Create("dhole.integrations.webhooks.subscriptions.set-enabled", "Integraciones · Habilitar o deshabilitar suscripción", "Autoriza únicamente esta acción; conserva los controles de seguridad del servicio."),
        ScopeCatalog.Create("dhole.integrations.carriers.credentials.edit", "Integraciones · Configurar o rotar credenciales de naviera", "Autoriza únicamente esta acción; conserva los controles de seguridad del servicio."),
        ScopeCatalog.Create("dhole.integrations.carriers.endpoints.test", "Integraciones · Probar endpoint de naviera", "Autoriza únicamente esta acción; conserva los controles de seguridad del servicio."),
    ];
}
