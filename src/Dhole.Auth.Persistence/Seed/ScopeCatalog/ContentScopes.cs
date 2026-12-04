namespace Dhole.Auth.Persistence.Seed;

internal static class ContentScopes
{
    public static IReadOnlyCollection<ScopeSeedDefinition> All =>
        [
            ScopeCatalog.Create("content.signatures.view", "Ver firmas de correo", "Permite consultar, previsualizar, copiar y descargar firmas corporativas."),
            ScopeCatalog.Create("content.signatures.create", "Crear firmas de correo", "Permite registrar nuevas firmas corporativas."),
            ScopeCatalog.Create("content.signatures.edit", "Editar firmas de correo", "Permite modificar firmas corporativas existentes."),
            ScopeCatalog.Create("content.signatures.delete", "Eliminar firmas de correo", "Permite eliminar firmas corporativas.")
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
