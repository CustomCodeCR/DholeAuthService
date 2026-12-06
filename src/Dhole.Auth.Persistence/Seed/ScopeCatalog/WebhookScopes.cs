namespace Dhole.Auth.Persistence.Seed;

internal static class WebhookScopes
{
    public const string Read = "integrations.webhooks.read";
    public static IReadOnlyCollection<ScopeSeedDefinition> All =>
    [
        ScopeCatalog.Create(Read, "Integraciones · Webhooks · Consultar",
            "Permite consultar suscripciones y metadatos de recepción y procesamiento de webhooks, sin credenciales, payloads ni permiso para activar la recepción pública.")
    ];
}
