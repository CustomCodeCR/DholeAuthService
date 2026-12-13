namespace Dhole.Auth.Persistence.Seed;

internal static class StorageScopes
{
    public static IReadOnlyCollection<ScopeSeedDefinition> All =>
        [
            ScopeCatalog.Create(
                "storage.files.create",
                "Cargar archivos en Storage",
                "Permite cargar archivos y asociarlos con entidades de los servicios."
            ),
            ScopeCatalog.Create(
                "storage.files.view",
                "Ver archivos de Storage",
                "Permite consultar el panel, metadatos, referencias y versiones de archivos."
            ),
            ScopeCatalog.Create(
                "storage.files.download",
                "Descargar archivos de Storage",
                "Permite descargar el contenido almacenado."
            ),
            ScopeCatalog.Create(
                "storage.files.delete",
                "Eliminar archivos de Storage",
                "Permite eliminar archivos y sus versiones físicas."
            ),
            ScopeCatalog.Create(
                "storage.files.version",
                "Administrar versiones de Storage",
                "Permite cargar nuevas versiones y cambiar la versión actual de un archivo."
            ),
            ScopeCatalog.Create(
                "storage.providers.view",
                "Ver proveedores de Storage",
                "Permite consultar los proveedores de almacenamiento configurados."
            ),
            ScopeCatalog.Create(
                "storage.providers.create",
                "Crear proveedores de Storage",
                "Permite registrar proveedores Local, MinIO, S3 o Azure Blob."
            ),
            ScopeCatalog.Create(
                "storage.providers.update",
                "Actualizar proveedores de Storage",
                "Permite modificar proveedores y su configuración."
            ),
            ScopeCatalog.Create(
                "storage.providers.set-active",
                "Activar/Inactivar proveedores de Storage",
                "Permite activar o inactivar proveedores de almacenamiento."
            ),
            ScopeCatalog.Create("dhole.storage.files.view", "Storage · Listar archivos", "Autoriza exclusivamente la acción indicada de almacenamiento."),
            ScopeCatalog.Create("dhole.storage.files.view-summary", "Storage · Consultar indicadores", "Autoriza exclusivamente la acción indicada de almacenamiento."),
            ScopeCatalog.Create("dhole.storage.files.view-detail", "Storage · Consultar detalle de archivo", "Autoriza exclusivamente la acción indicada de almacenamiento."),
            ScopeCatalog.Create("dhole.storage.files.view-by-entity", "Storage · Consultar archivos por entidad", "Autoriza exclusivamente la acción indicada de almacenamiento."),
            ScopeCatalog.Create("dhole.storage.versions.create", "Storage · Cargar versión", "Autoriza exclusivamente la acción indicada de almacenamiento."),
            ScopeCatalog.Create("dhole.storage.versions.set-current", "Storage · Cambiar versión actual", "Autoriza exclusivamente la acción indicada de almacenamiento."),
            ScopeCatalog.Create("dhole.storage.files.delete", "Storage · Eliminar archivo", "Autoriza exclusivamente la acción indicada de almacenamiento."),
            ScopeCatalog.Create("dhole.storage.providers.view", "Storage · Listar proveedores", "Autoriza exclusivamente la acción indicada de almacenamiento."),
            ScopeCatalog.Create("dhole.storage.providers.view-detail", "Storage · Consultar proveedor", "Autoriza exclusivamente la acción indicada de almacenamiento."),
            ScopeCatalog.Create("dhole.storage.providers.create", "Storage · Crear proveedor", "Autoriza exclusivamente la acción indicada de almacenamiento."),
            ScopeCatalog.Create("dhole.storage.providers.edit", "Storage · Editar proveedor", "Autoriza exclusivamente la acción indicada de almacenamiento."),
            ScopeCatalog.Create("dhole.storage.providers.set-active", "Storage · Activar o desactivar proveedor", "Autoriza exclusivamente la acción indicada de almacenamiento."),
            ScopeCatalog.Create("dhole.storage.operations-documents.create", "Storage · Cargar documento operativo", "Autoriza esta acción documental sin sustituir los controles de empresa, recurso, equipo o etapa."),
            ScopeCatalog.Create("dhole.storage.operations-documents.view-registration", "Storage · Consultar registro documental", "Autoriza esta acción documental sin sustituir los controles de empresa, recurso, equipo o etapa."),
            ScopeCatalog.Create("dhole.storage.operations-documents.download", "Storage · Descargar documento operativo", "Autoriza esta acción documental sin sustituir los controles de empresa, recurso, equipo o etapa."),
            ScopeCatalog.Create("dhole.storage.files.create", "Storage · Cargar archivo general", "Autoriza exclusivamente esta acción; no concede acceso a documentos protegidos de Operations."),
            ScopeCatalog.Create("dhole.storage.files.download", "Storage · Descargar archivo general", "Autoriza exclusivamente esta acción; no concede acceso a documentos protegidos de Operations."),
            ScopeCatalog.Create("dhole.storage.marketing-files.create", "Storage · Cargar medio de Marketing", "Autoriza exclusivamente esta acción; no concede acceso a documentos protegidos de Operations."),
        ];
}
