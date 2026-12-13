namespace Dhole.Auth.Persistence.Seed;

internal static class ConfigScopes
{
    public static IReadOnlyCollection<ScopeSeedDefinition> All =>
        [
            ScopeCatalog.Create("dhole.config.operations.destination-profiles.resolve", "Config · Operations · Resolver perfiles de destino", "Acción específica; conserva las restricciones de acceso al expediente y destino."),
            ScopeCatalog.Create("dhole.config.operations.route-locations.resolve", "Config · Operations · Resolver ubicaciones de ruta", "Acción específica; conserva las restricciones de acceso al expediente y destino."),
            ScopeCatalog.Create("dhole.config.operations.transition-rules.view", "Config · Operations · Consultar reglas de transición", "Acción específica; conserva las restricciones de acceso al expediente y destino."),
            // Catalog groups
            ScopeCatalog.Create(
                "config.catalog-groups.create",
                "Crear catálogos",
                "Permite crear grupos de catálogos."
            ),
            ScopeCatalog.Create(
                "config.catalog-groups.view",
                "Ver catálogos",
                "Permite ver grupos de catálogos."
            ),
            ScopeCatalog.Create(
                "config.catalog-groups.update",
                "Actualizar catálogos",
                "Permite actualizar grupos de catálogos."
            ),
            ScopeCatalog.Create(
                "config.catalog-groups.delete",
                "Eliminar catálogos",
                "Permite eliminar grupos de catálogos."
            ),
            ScopeCatalog.Create(
                "config.catalog-groups.set-active",
                "Activar/Inactivar catálogos",
                "Permite activar o inactivar grupos de catálogos."
            ),
            // Catalog items
            ScopeCatalog.Create(
                "config.catalog-items.create",
                "Crear items de catálogo",
                "Permite crear items dentro de un catálogo."
            ),
            ScopeCatalog.Create(
                "config.catalog-items.view",
                "Ver items de catálogo",
                "Permite ver items de catálogos."
            ),
            ScopeCatalog.Create(
                "config.catalog-items.update",
                "Actualizar items de catálogo",
                "Permite actualizar items de catálogos."
            ),
            ScopeCatalog.Create(
                "config.catalog-items.delete",
                "Eliminar items de catálogo",
                "Permite eliminar items de catálogos."
            ),
            ScopeCatalog.Create(
                "config.catalog-items.set-active",
                "Activar/Inactivar items de catálogo",
                "Permite activar o inactivar items de catálogos."
            ),
            ScopeCatalog.Create(
                "config.catalog-items.change-sort-order",
                "Cambiar orden de items",
                "Permite cambiar el orden de los items dentro de un catálogo."
            ),
            // Selects / lookups
            ScopeCatalog.Create(
                "config.catalog-selects.view",
                "Ver selects de catálogos",
                "Permite consultar catálogos en formato de selección."
            ),
            ScopeCatalog.Create(
                "config.select",
                "Seleccionar configuración",
                "Alias compatible para consultar catálogos en formato de selección desde clientes de Pricing y Web."
            ),
            ScopeCatalog.Create(
                "config.catalog-items.validate",
                "Validar items de catálogo",
                "Permite validar si un item existe y está activo dentro de un catálogo."
            ),
            ScopeCatalog.Create("dhole.config.catalog-groups.view", "Config · Grupos de catálogos · Listar", "Autoriza exclusivamente la acción indicada de catálogos."),
            ScopeCatalog.Create("dhole.config.catalog-groups.view-detail", "Config · Grupos de catálogos · Consultar detalle", "Autoriza exclusivamente la acción indicada de catálogos."),
            ScopeCatalog.Create("dhole.config.catalog-groups.select", "Config · Grupos de catálogos · Consultar selector", "Autoriza exclusivamente la acción indicada de catálogos."),
            ScopeCatalog.Create("dhole.config.catalog-groups.create", "Config · Grupos de catálogos · Crear", "Autoriza exclusivamente la acción indicada de catálogos."),
            ScopeCatalog.Create("dhole.config.catalog-groups.edit", "Config · Grupos de catálogos · Editar", "Autoriza exclusivamente la acción indicada de catálogos."),
            ScopeCatalog.Create("dhole.config.catalog-groups.set-active", "Config · Grupos de catálogos · Activar/desactivar", "Autoriza exclusivamente la acción indicada de catálogos."),
            ScopeCatalog.Create("dhole.config.catalog-groups.delete", "Config · Grupos de catálogos · Eliminar", "Autoriza exclusivamente la acción indicada de catálogos."),
            ScopeCatalog.Create("dhole.config.catalog-items.select", "Config · Elementos de catálogos · Consultar selector compartido", "Permite consultar opciones de referencia sin permisos administrativos."),
            ScopeCatalog.Create("dhole.config.catalog-items.realtime-access", "Config · Elementos de catálogos · Suscripción realtime", "Autoriza la comprobación de acceso al canal de invalidación de catálogos."),
            ScopeCatalog.Create("dhole.config.catalog-items.view", "Config · Elementos de catálogos · Listar", "Autoriza exclusivamente la acción indicada de catálogos."),
            ScopeCatalog.Create("dhole.config.catalog-items.view-by-group", "Config · Elementos de catálogos · Consultar por grupo", "Autoriza exclusivamente la acción indicada de catálogos."),
            ScopeCatalog.Create("dhole.config.catalog-items.view-detail", "Config · Elementos de catálogos · Consultar detalle", "Autoriza exclusivamente la acción indicada de catálogos."),
            ScopeCatalog.Create("dhole.config.catalog-items.validate", "Config · Elementos de catálogos · Validar", "Autoriza exclusivamente la acción indicada de catálogos."),
            ScopeCatalog.Create("dhole.config.catalog-items.create", "Config · Elementos de catálogos · Crear", "Autoriza exclusivamente la acción indicada de catálogos."),
            ScopeCatalog.Create("dhole.config.catalog-items.create-for-group", "Config · Elementos de catálogos · Crear dentro del grupo", "Autoriza exclusivamente la acción indicada de catálogos."),
            ScopeCatalog.Create("dhole.config.catalog-items.edit", "Config · Elementos de catálogos · Editar", "Autoriza exclusivamente la acción indicada de catálogos."),
            ScopeCatalog.Create("dhole.config.catalog-items.set-active", "Config · Elementos de catálogos · Activar/desactivar", "Autoriza exclusivamente la acción indicada de catálogos."),
            ScopeCatalog.Create("dhole.config.catalog-items.change-sort-order", "Config · Elementos de catálogos · Cambiar orden", "Autoriza exclusivamente la acción indicada de catálogos."),
            ScopeCatalog.Create("dhole.config.catalog-items.delete", "Config · Elementos de catálogos · Eliminar", "Autoriza exclusivamente la acción indicada de catálogos."),
        ];
}
