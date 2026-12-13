namespace Dhole.Auth.Persistence.Seed;

internal static class AnalyticsScopes
{
    public static IReadOnlyCollection<ScopeSeedDefinition> All =>
    [
        ScopeCatalog.Create("analytics.dashboard.view", "Analytics · Consultar dashboards", "Consulta de dashboards autorizados; no concede acceso a fuentes."),
        ScopeCatalog.Create("analytics.dashboard.create", "Analytics · Crear dashboards", "Crear configuraciones propias."),
        ScopeCatalog.Create("analytics.dashboard.edit", "Analytics · Editar dashboards", "Editar configuraciones con ACL de escritura."),
        ScopeCatalog.Create("analytics.dashboard.delete", "Analytics · Eliminar dashboards", "Eliminar configuraciones autorizadas."),
        ScopeCatalog.Create("analytics.dashboard.share", "Analytics · Compartir dashboards", "Compartir configuración sin transferir permisos sobre los datos."),
        ScopeCatalog.Create("analytics.dashboard.publish", "Analytics · Publicar dashboards", "Publicar dashboards autorizados."),
        ScopeCatalog.Create("analytics.dashboard.manage", "Analytics · Administrar dashboards", "Administración sujeta a ACL y auditoría."),
        ScopeCatalog.Create("analytics.datasource.query", "Analytics · Consultar fuentes", "Consultar exclusivamente fuentes, campos y registros autorizados."),
        ScopeCatalog.Create("analytics.datasource.manage", "Analytics · Administrar catálogo", "Administrar metadatos de fuentes; no autoriza consultar sus registros."),
        ScopeCatalog.Create("analytics.formula.create", "Analytics · Crear fórmulas", "Crear expresiones personales."),
        ScopeCatalog.Create("analytics.formula.manage", "Analytics · Administrar fórmulas", "Administrar fórmulas autorizadas."),
        ScopeCatalog.Create("analytics.metric.publish", "Analytics · Publicar métricas", "Publicar definiciones oficiales verificadas."),
        ScopeCatalog.Create("analytics.export", "Analytics · Exportar resultados", "Exportar exclusivamente resultados autorizados."),
        ScopeCatalog.Create("analytics.report.schedule", "Analytics · Programar reportes", "Programar entregas autorizadas."),
        ScopeCatalog.Create("analytics.alert.manage", "Analytics · Administrar alertas", "Administrar reglas y destinatarios autorizados."),
        ScopeCatalog.Create("analytics.goal.manage", "Analytics · Administrar metas", "Administrar metas autorizadas."),
        ScopeCatalog.Create("analytics.ai.use", "Analytics · Usar Analytics con IA", "Construir consultas validadas sin ampliar permisos."),
        ScopeCatalog.Create("dhole.analytics.datasets.view", "Analytics · Consultar datasets", "Acción específica del catálogo; no concede acceso a registros de fuentes."),
        ScopeCatalog.Create("dhole.analytics.datasets.view-detail", "Analytics · Consultar detalle de dataset", "Acción específica del catálogo; no concede acceso a registros de fuentes."),
        ScopeCatalog.Create("dhole.analytics.metrics.view", "Analytics · Consultar métricas", "Acción específica del catálogo; no concede acceso a registros de fuentes."),
        ScopeCatalog.Create("dhole.analytics.catalog-drafts.view", "Analytics · Consultar borrador actual", "Acción específica del catálogo; no concede acceso a registros de fuentes."),
        ScopeCatalog.Create("dhole.analytics.catalog-drafts.view-detail", "Analytics · Consultar revisión de borrador", "Acción específica del catálogo; no concede acceso a registros de fuentes."),
        ScopeCatalog.Create("dhole.analytics.catalog-drafts.create", "Analytics · Crear revisión de borrador", "Acción específica del catálogo; no concede acceso a registros de fuentes."),
        ScopeCatalog.Create("dhole.analytics.status.view", "Analytics · Consultar estado", "Acción específica; mantiene autorización de propietario, fuentes y campos cuando corresponda."),
        ScopeCatalog.Create("dhole.analytics.workspace.view", "Analytics · Consultar espacio de dashboards", "Acción específica; mantiene autorización de propietario, fuentes y campos cuando corresponda."),
        ScopeCatalog.Create("dhole.analytics.workspace.save", "Analytics · Guardar espacio de dashboards", "Acción específica; mantiene autorización de propietario, fuentes y campos cuando corresponda."),
        ScopeCatalog.Create("dhole.analytics.formulas.preview", "Analytics · Previsualizar fórmula", "Acción específica; mantiene autorización de propietario, fuentes y campos cuando corresponda."),
        ScopeCatalog.Create("dhole.analytics.studio.datasets.view", "Analytics · Consultar datasets de Studio", "Acción específica; mantiene autorización de propietario, fuentes y campos cuando corresponda."),
        ScopeCatalog.Create("dhole.analytics.studio.query.execute", "Analytics · Ejecutar consultas de Studio", "Acción específica; mantiene autorización de propietario, fuentes y campos cuando corresponda."),
    ];
}
