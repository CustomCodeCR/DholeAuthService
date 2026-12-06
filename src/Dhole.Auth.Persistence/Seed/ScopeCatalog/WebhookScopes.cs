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
            "Permite crear y editar borradores OAuth deshabilitados junto con el permiso de consulta. No permite emitir credenciales ni activar la recepción pública.")
    ];
}
