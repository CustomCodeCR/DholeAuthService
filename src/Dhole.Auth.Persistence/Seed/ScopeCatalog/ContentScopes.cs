namespace Dhole.Auth.Persistence.Seed;

internal static class ContentScopes
{
    public static IReadOnlyCollection<ScopeSeedDefinition> All =>
        [
            ScopeCatalog.Create("content.signatures.view", "Ver firmas de correo", "Permite consultar, previsualizar, copiar y descargar firmas corporativas."),
            ScopeCatalog.Create("content.signatures.create", "Crear firmas de correo", "Permite registrar nuevas firmas corporativas."),
            ScopeCatalog.Create("content.signatures.edit", "Editar firmas de correo", "Permite modificar firmas corporativas existentes."),
            ScopeCatalog.Create("content.signatures.delete", "Eliminar firmas de correo (compatibilidad temporal)", "Permiso anterior conservado durante la auditoría de consumidores."),
            ScopeCatalog.Create("dhole.content.signatures.view", "Firmas corporativas · Consultar listado", "Autoriza la operación indicada; conserva los requisitos de acceso existentes."),
            ScopeCatalog.Create("dhole.content.signatures.view-detail", "Firmas corporativas · Consultar detalle", "Autoriza la operación indicada; conserva los requisitos de acceso existentes."),
            ScopeCatalog.Create("dhole.content.signatures.subscribe", "Firmas corporativas · Suscribirse a actualizaciones", "Autoriza la operación indicada; conserva los requisitos de acceso existentes."),
            ScopeCatalog.Create("dhole.content.signatures.create", "Firmas corporativas · Crear", "Autoriza la operación indicada; conserva los requisitos de acceso existentes."),
            ScopeCatalog.Create("dhole.content.signatures.edit", "Firmas corporativas · Editar", "Autoriza la operación indicada; conserva los requisitos de acceso existentes."),
            ScopeCatalog.Create("dhole.content.signatures.delete", "Firmas corporativas · Eliminar", "Autoriza la operación indicada; conserva los requisitos de acceso existentes."),
        ];

    // Migration only: these identifiers are never seeded as permissions.
    public static IReadOnlyDictionary<string, string> RetiredSignatureGrants { get; } =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["cms.view"] = "content.signatures.view",
            ["cms.create"] = "content.signatures.create",
            ["cms.edit"] = "content.signatures.edit",
            ["cms.delete"] = "content.signatures.delete"
        };
}
