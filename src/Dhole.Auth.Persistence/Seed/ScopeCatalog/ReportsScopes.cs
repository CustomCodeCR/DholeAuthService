namespace Dhole.Auth.Persistence.Seed;

internal static class ReportsScopes
{
    public static IReadOnlyCollection<ScopeSeedDefinition> All =>
        [
            ScopeCatalog.Create(
                "reports.templates.create",
                "Crear plantillas de reportes",
                "Permite crear plantillas HTML de reportes desde el diseñador visual."
            ),
            ScopeCatalog.Create(
                "reports.templates.view",
                "Ver plantillas de reportes",
                "Permite consultar plantillas, su configuración y vista previa PDF."
            ),
            ScopeCatalog.Create(
                "reports.templates.update",
                "Modificar plantillas de reportes",
                "Permite modificar plantillas HTML y regenerar su vista previa PDF."
            ),
            ScopeCatalog.Create(
                "reports.templates.delete",
                "Eliminar plantillas de reportes",
                "Permite eliminar plantillas de reportes."
            ),
            ScopeCatalog.Create(
                "reports.reports.generate",
                "Generar reportes",
                "Permite generar y descargar reportes PDF, XLSX y CSV desde una plantilla."
            ),
            ScopeCatalog.Create("dhole.reports.templates.view", "Reportes · Consultar plantillas", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.reports.templates.view-by-code", "Reportes · Consultar plantilla por código", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.reports.templates.view-detail", "Reportes · Consultar detalle de plantilla", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.reports.templates.download-preview", "Reportes · Descargar vista previa PDF", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.reports.templates.render-preview", "Reportes · Renderizar vista previa", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.reports.templates.create", "Reportes · Crear plantilla", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.reports.templates.edit", "Reportes · Editar plantilla", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.reports.templates.delete", "Reportes · Eliminar plantilla", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.reports.reports.generate", "Reportes · Generar reporte por ID", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.reports.reports.generate-by-code", "Reportes · Generar reporte por código", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.reports.content-analytics.summary.view", "Reportes · Analítica de contenido · resumen", "Autoriza únicamente la lectura indicada; asignación explícita."),
            ScopeCatalog.Create("dhole.reports.content-analytics.pages.view", "Reportes · Analítica de contenido · páginas", "Autoriza únicamente la lectura indicada; asignación explícita."),
            ScopeCatalog.Create("dhole.reports.content-analytics.campaigns.view", "Reportes · Analítica de contenido · campañas", "Autoriza únicamente la lectura indicada; asignación explícita."),
            ScopeCatalog.Create("dhole.reports.content-analytics.forms.view", "Reportes · Analítica de contenido · formularios", "Autoriza únicamente la lectura indicada; asignación explícita."),
            ScopeCatalog.Create("dhole.reports.content-analytics.interactions.view", "Reportes · Analítica de contenido · interacciones", "Autoriza únicamente la lectura indicada; asignación explícita."),
            ScopeCatalog.Create("dhole.reports.tabular.generate", "Reportes · Generar archivo tabular", "Autoriza generar archivos XLSX o CSV; asignación explícita."),
        ];
}
