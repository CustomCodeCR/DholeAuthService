namespace Dhole.Auth.Persistence.Seed;

/// <summary>Administra las APIs propias de Dhole publicadas para integraciones de terceros.</summary>
internal static class ThirdPartyScopes
{
    public const string Manage = "integrations.thirdparty.manage";

    public static IReadOnlyCollection<ScopeSeedDefinition> All =>
    [
        ScopeCatalog.Create(
            Manage,
            "Integraciones · APIs para terceros · Administrar",
            "Permite publicar o deshabilitar contratos API, seleccionar rutas internas autorizadas y generar, limitar o revocar API keys para sistemas externos."),
        ScopeCatalog.Create("dhole.gateway.third-party.status.view", "Gateway · APIs de terceros · Consultar estado", "Autoriza GET /api/integrations/third-party/status."),
        ScopeCatalog.Create("dhole.gateway.third-party.catalog.view", "Gateway · APIs de terceros · Consultar catálogo", "Autoriza GET /api/integrations/third-party/catalog."),
        ScopeCatalog.Create("dhole.gateway.third-party.services.view", "Gateway · APIs de terceros · Consultar servicios", "Autoriza GET /api/integrations/third-party/services."),
        ScopeCatalog.Create("dhole.gateway.third-party.routes.discover", "Gateway · APIs de terceros · Descubrir rutas", "Autoriza GET /api/integrations/third-party/discover/{service}."),
        ScopeCatalog.Create("dhole.gateway.third-party.routes.resolve", "Gateway · APIs de terceros · Resolver ruta", "Autoriza POST /api/integrations/third-party/resolve."),
        ScopeCatalog.Create("dhole.gateway.third-party.endpoints.view", "Gateway · APIs de terceros · Listar APIs", "Autoriza GET /api/integrations/third-party/endpoints."),
        ScopeCatalog.Create("dhole.gateway.third-party.endpoints.create", "Gateway · APIs de terceros · Crear borrador", "Autoriza POST /api/integrations/third-party/endpoints."),
        ScopeCatalog.Create("dhole.gateway.third-party.endpoints.edit", "Gateway · APIs de terceros · Editar o publicar API", "Autoriza PUT /api/integrations/third-party/endpoints/{id:guid}."),
        ScopeCatalog.Create("dhole.gateway.third-party.endpoint-keys.view", "Gateway · APIs de terceros · Consultar claves de API", "Autoriza GET /api/integrations/third-party/endpoints/{id:guid}/keys."),
        ScopeCatalog.Create("dhole.gateway.third-party.endpoint-keys.create", "Gateway · APIs de terceros · Emitir clave vinculada", "Autoriza POST /api/integrations/third-party/endpoints/{id:guid}/keys."),
        ScopeCatalog.Create("dhole.gateway.third-party.keys.view", "Gateway · APIs de terceros · Listar claves", "Autoriza GET /api/integrations/third-party/keys."),
        ScopeCatalog.Create("dhole.gateway.third-party.keys.create", "Gateway · APIs de terceros · Emitir clave independiente", "Autoriza POST /api/integrations/third-party/keys."),
        ScopeCatalog.Create("dhole.gateway.third-party.keys.assign-endpoints", "Gateway · APIs de terceros · Asignar accesos", "Autoriza PUT /api/integrations/third-party/keys/{id:guid}/endpoints."),
        ScopeCatalog.Create("dhole.gateway.third-party.keys.revoke", "Gateway · APIs de terceros · Revocar clave", "Autoriza DELETE /api/integrations/third-party/keys/{id:guid}."),
        ScopeCatalog.Create("dhole.gateway.third-party.preview.execute", "Gateway · APIs de terceros · Previsualizar GET", "Autoriza POST /api/integrations/third-party/preview.")
    ];
}
