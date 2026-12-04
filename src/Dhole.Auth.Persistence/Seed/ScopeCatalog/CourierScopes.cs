namespace Dhole.Auth.Persistence.Seed;
internal static class CourierScopes
{
    public static IReadOnlyCollection<ScopeSeedDefinition> All =>
    [
        ScopeCatalog.Create("courier.miami-locker.read","Courier · Consultar casilleros","Permite consultar casilleros y descargar su PDF."),
        ScopeCatalog.Create("courier.miami-locker.create","Courier · Crear casilleros","Permite consultar Hacienda y asignar un casillero nuevo."),
        ScopeCatalog.Create("courier.miami-locker.update","Courier · Modificar casilleros","Permite editar los datos del cliente."),
        ScopeCatalog.Create("courier.miami-locker.delete","Courier · Eliminar casilleros","Permite dar de baja un casillero sin reutilizar su código CF."),
        ScopeCatalog.Create("courier.miami-locker.notify","Courier · Notificar casilleros","Permite reenviar la asignación al correo del cliente."),
        ScopeCatalog.Create("courier.miami-locker.sequence.read","Courier · Consultar consecutivo","Consulta administrativa del consecutivo CF; superusuarios."),
        ScopeCatalog.Create("courier.miami-locker.sequence.manage","Courier · Configurar consecutivo","Activa y configura el siguiente número CF; superusuarios."),
        ScopeCatalog.Create("courier.miami-locker.import","Courier · Importar históricos","Importa códigos CF históricos antes de activar el consecutivo; superusuarios."),
    ];
}
