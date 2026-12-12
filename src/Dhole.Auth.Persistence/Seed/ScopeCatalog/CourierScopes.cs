namespace Dhole.Auth.Persistence.Seed;

internal static class CourierScopes
{
    public static IReadOnlyCollection<ScopeSeedDefinition> All =>
    [
        ScopeCatalog.Create("galago.courier.lockers.view", "Galago · Courier · Consultar casilleros", "Autoriza exclusivamente: Consultar casilleros."),
        ScopeCatalog.Create("galago.courier.lockers.view-detail", "Galago · Courier · Consultar detalle", "Autoriza exclusivamente: Consultar detalle."),
        ScopeCatalog.Create("galago.courier.lockers.subscribe", "Galago · Courier · Suscribirse a cambios del casillero", "Autoriza exclusivamente: Suscribirse a cambios del casillero."),
        ScopeCatalog.Create("galago.courier.lockers.download-pdf", "Galago · Courier · Descargar PDF de asignación", "Autoriza exclusivamente: Descargar PDF de asignación."),
        ScopeCatalog.Create("galago.courier.lockers.create", "Galago · Courier · Crear casilleros", "Autoriza exclusivamente: Crear casilleros."),
        ScopeCatalog.Create("galago.courier.lockers.lookup-taxpayer", "Galago · Courier · Consultar Hacienda", "Autoriza exclusivamente: Consultar Hacienda."),
        ScopeCatalog.Create("galago.courier.lockers.edit", "Galago · Courier · Editar casilleros", "Autoriza exclusivamente: Editar casilleros."),
        ScopeCatalog.Create("galago.courier.lockers.delete", "Galago · Courier · Eliminar casilleros", "Autoriza exclusivamente: Eliminar casilleros."),
        ScopeCatalog.Create("galago.courier.lockers.notify", "Galago · Courier · Reenviar asignación", "Autoriza exclusivamente: Reenviar asignación."),
        ScopeCatalog.Create("galago.courier.sequence.view", "Galago · Courier · Consultar consecutivo CF", "Autoriza exclusivamente: Consultar consecutivo CF."),
        ScopeCatalog.Create("galago.courier.sequence.edit", "Galago · Courier · Configurar consecutivo CF", "Autoriza exclusivamente: Configurar consecutivo CF."),
        ScopeCatalog.Create("galago.courier.lockers.import", "Galago · Courier · Importar casilleros históricos", "Autoriza exclusivamente: Importar casilleros históricos."),
        ScopeCatalog.Create("galago.courier.lockers.test-notification", "Galago · Courier · Probar envío de correo", "Autoriza exclusivamente: Probar envío de correo."),
    ];

    // Map only permissions that were previously required by the corresponding endpoint.
    // The test-email endpoint had an AND requirement and a superuser restriction.
    // Do not infer its permission from either grant alone; it is reviewed separately.
    internal static IReadOnlyDictionary<string, string[]> RetiredGrants { get; } =
        new Dictionary<string, string[]>
        {
            ["courier.miami-locker.read"] = ["galago.courier.lockers.view", "galago.courier.lockers.view-detail", "galago.courier.lockers.subscribe", "galago.courier.lockers.download-pdf"],
            ["courier.miami-locker.create"] = ["galago.courier.lockers.create", "galago.courier.lockers.lookup-taxpayer"],
            ["courier.miami-locker.update"] = ["galago.courier.lockers.edit"],
            ["courier.miami-locker.delete"] = ["galago.courier.lockers.delete"],
            ["courier.miami-locker.notify"] = ["galago.courier.lockers.notify"],
            ["courier.miami-locker.sequence.read"] = ["galago.courier.sequence.view"],
            ["courier.miami-locker.sequence.manage"] = ["galago.courier.sequence.edit"],
            ["courier.miami-locker.import"] = ["galago.courier.lockers.import"],
        };
}
