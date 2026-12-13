namespace Dhole.Auth.Persistence.Seed;

internal static class PricingScopes
{
    public static IReadOnlyCollection<ScopeSeedDefinition> All =>
        [
            ScopeCatalog.Create(
                "pricing.competitor-analysis.manage",
                "Administrar análisis de la competencia",
                "Permite abrir, registrar y visualizar reportes HTML de análisis de competencia almacenados en Storage."
            ),
            ScopeCatalog.Create(
                "pricing.workspace.access",
                "Acceder a Pricing",
                "Permite trabajar únicamente dentro del módulo de Pricing."
            ),
            ScopeCatalog.Create(
                "pricing.manual-ocean-freight.create",
                "Crear flete marítimo manual",
                "Permite crear fletes marítimos manuales desde Pantalla 6 sin otorgar permisos de revisión o aprobación de tarifas importadas."
            ),
            ScopeCatalog.Create(
                "pricing.import-fcl-rate.review",
                "Revisar y aprobar tarifas recibidas",
                "Permite ver, revisar, comentar, aprobar y rechazar tarifas recibidas por correo o extracción."
            ),
            ScopeCatalog.Create("pricing.cost.create", "Crear costos", "Permite crear costos base de Pricing."),
            ScopeCatalog.Create("pricing.cost.view", "Ver costos", "Permite consultar costos base de Pricing."),
            ScopeCatalog.Create("pricing.cost.update", "Actualizar costos", "Permite modificar costos base de Pricing."),
            ScopeCatalog.Create("pricing.cost.delete", "Eliminar costos", "Permite eliminar costos base de Pricing."),
            ScopeCatalog.Create("pricing.cost.set-active", "Activar/Inactivar costos", "Permite activar o inactivar costos base de Pricing."),
            ScopeCatalog.Create("pricing.cost.select", "Seleccionar costos", "Permite consultar costos para listas de selección."),
            ScopeCatalog.Create("pricing.rate-term.create", "Crear condiciones de tarifa", "Permite crear ítems reutilizables de Incluye, Sujeto a y No incluye."),
            ScopeCatalog.Create("pricing.rate-term.view", "Ver condiciones de tarifa", "Permite consultar el catálogo de condiciones comerciales."),
            ScopeCatalog.Create("pricing.rate-term.update", "Actualizar condiciones de tarifa", "Permite modificar categoría, texto y orden de las condiciones comerciales."),
            ScopeCatalog.Create("pricing.rate-term.delete", "Eliminar condiciones comerciales", "Permite eliminar condiciones comerciales del catálogo."),
            ScopeCatalog.Create("pricing.rate-term.set-active", "Activar/Inactivar condiciones", "Permite activar o inactivar condiciones comerciales del catálogo."),
            ScopeCatalog.Create("pricing.rate-term.select", "Seleccionar condiciones", "Permite usar condiciones comerciales al crear o editar tarifas."),
            ScopeCatalog.Create("pricing.import-fcl-rate.create", "Importar tarifas FCL", "Permite importar tarifas FCL desde archivos o correo."),
            ScopeCatalog.Create("pricing.import-fcl-rate.view", "Ver tarifas FCL importadas", "Permite consultar las tarifas FCL recibidas e importadas."),
            ScopeCatalog.Create("pricing.import-fcl-rate.delete", "Eliminar tarifas FCL importadas", "Permite eliminar tarifas FCL importadas."),
            ScopeCatalog.Create("pricing.import-fcl-rate.approve", "Preaprobar tarifas FCL importadas", "Permite preaprobar manualmente tarifas FCL que ya pasaron la preautorización automática."),
            ScopeCatalog.Create("pricing.import-fcl-rate.reject", "Rechazar tarifas FCL importadas", "Permite rechazar tarifas FCL recibidas o importadas."),
            ScopeCatalog.Create("pricing.import-fcl-rate.create-as-rate", "Crear tarifa desde importación FCL", "Permite convertir una tarifa FCL importada en una tarifa oficial."),
            ScopeCatalog.Create("pricing.own-lcl-consolidation.create", "Consolidados propios LCL · Crear", "Permite crear nuevos consolidados LCL propios; no permite modificar los ya existentes."),
            ScopeCatalog.Create("pricing.own-lcl-consolidation.update", "Consolidados propios LCL · Actualizar", "Permite renombrar, modificar costos, cargos, matrices y escenarios de consolidados LCL propios existentes."),
            ScopeCatalog.Create("pricing.own-lcl-consolidation.view", "Consolidados propios LCL · Ver", "Permite consultar consolidados LCL propios, capacidades, matrices y cotizaciones relacionadas sin modificarlos."),
            ScopeCatalog.Create(
                "pricing.rate-request.create",
                "Crear solicitudes de tarifa",
                "Permite a vendedores completar las pantallas iniciales del wizard y enviar una solicitud abierta a Pricing."
            ),
            ScopeCatalog.Create(
                "pricing.rate-request.view-selected",
                "Ver solicitudes de vendedores asignados",
                "Permite consultar y exportar las solicitudes y tarifas propias y únicamente de los vendedores asignados al usuario."
            ),
            ScopeCatalog.Create(
                "pricing.rate-request.view-all",
                "Ver todas las solicitudes de tarifa",
                "Permite consultar y exportar las solicitudes y tarifas de todos los vendedores."
            ),
            ScopeCatalog.Create(
                "pricing.rate-request.report.view-all",
                "Ver reporte completo de tarifas solicitadas",
                "Permite consultar y exportar el reporte de todas las tarifas solicitadas sin otorgar permisos operativos globales sobre Pricing."
            ),
            ScopeCatalog.Create(
                "pricing.rate-request.visibility.manage",
                "Administrar visibilidad de vendedores",
                "Scope legado para compatibilidad con asignaciones comerciales existentes."
            ),
            ScopeCatalog.Create(
                "pricing.seller.assignment.manage",
                "Asignar vendedores",
                "Permite asignar vendedores a otro usuario y administrar la visibilidad comercial delegada."
            ),
            ScopeCatalog.Create("pricing.rate.create", "Crear tarifas", "Permite crear tarifas oficiales de Pricing."),
            ScopeCatalog.Create("pricing.rate.view", "Ver tarifas", "Permite consultar tarifas oficiales de Pricing."),
            ScopeCatalog.Create("pricing.operations-review.status.read", "Pricing · Consultar estado de revisiones operativas", "Consulta únicamente el estado agregado de revisiones de un expediente de la empresa autenticada; no concede costos, edición ni aprobación."),
            ScopeCatalog.Create("pricing.rate.update", "Actualizar tarifas", "Permite modificar tarifas oficiales de Pricing."),
            ScopeCatalog.Create("pricing.rate.delete", "Eliminar tarifas", "Permite eliminar tarifas oficiales de Pricing."),
            ScopeCatalog.Create("pricing.sale.withdraw", "Retirar ventas aceptadas", "Permite retirar una venta previamente aceptada mediante el flujo comercial autorizado, con motivo obligatorio y notificación auditable."),
            ScopeCatalog.Create("pricing.sale.withdraw.notify", "Recibir avisos de retiro de ventas", "Identifica a los dos destinatarios autorizados de avisos de retiro de ventas; no permite retirar ni modificar cotizaciones."),
            ScopeCatalog.Create("pricing.rate.set-active", "Activar/Inactivar tarifas", "Permite activar o inactivar tarifas oficiales de Pricing."),
            ScopeCatalog.Create("pricing.rate.select", "Seleccionar tarifas", "Permite consultar tarifas para listas de selección."),
            ScopeCatalog.Create("pricing.rate.approve-low-margin", "Aprobar margen bajo", "Permite aprobar tarifas con margen menor al mínimo permitido."),
            ScopeCatalog.Create("pricing.rate.approve-freight", "Aprobar flete", "Permite aprobar o modificar manualmente la venta del flete internacional."),
            ScopeCatalog.Create("pricing.rate.report.export", "Exportar reporte de tarifas por categoría", "Permite descargar el reporte operativo de todas las categorías de tarifas oficiales, sin acceso a importes ni permisos operativos globales."),
            ScopeCatalog.Create("pricing.rate.report.generate", "Generar documento de tarifa", "Permite generar y descargar documentos comerciales de tarifas mediante las plantillas de Reports."),
            ScopeCatalog.Create("pricing.fcl-rate-detail.create", "Agregar detalle FCL", "Permite agregar detalles FCL a una tarifa oficial."),
            ScopeCatalog.Create("pricing.fcl-rate-detail.update", "Actualizar detalle FCL", "Permite modificar detalles FCL de una tarifa oficial."),
            ScopeCatalog.Create("pricing.fcl-rate-detail.delete", "Eliminar detalle FCL", "Permite eliminar detalles FCL de una tarifa oficial."),
            ScopeCatalog.Create("pricing.rate-cost-detail.create", "Agregar costo a tarifa", "Permite agregar costos aplicados a una tarifa oficial."),
            ScopeCatalog.Create("pricing.rate-cost-detail.update", "Actualizar costo de tarifa", "Permite modificar costos aplicados a una tarifa oficial."),
            ScopeCatalog.Create("pricing.rate-cost-detail.delete", "Eliminar costo de tarifa", "Permite eliminar costos aplicados a una tarifa oficial."),
            ScopeCatalog.Create("pricing.fcl-decisions.create", "Crear decisión FCL", "Permite generar recomendación tarifaria FCL."),
            ScopeCatalog.Create("pricing.fcl-decisions.view", "Ver decisiones FCL", "Permite consultar decisiones tarifarias FCL."),
            ScopeCatalog.Create("pricing.fcl-decisions.delete", "Eliminar decisión FCL", "Permite eliminar decisión tarifaria FCL."),
            ScopeCatalog.Create("pricing.market-benchmark.view", "Ver benchmark de mercado", "Permite consultar el benchmark de mercado asociado a una tarifa."),
            ScopeCatalog.Create("pricing.market-benchmark.calculate", "Calcular benchmark de mercado", "Permite calcular el benchmark de mercado para una ruta y contexto de cotización."),
            ScopeCatalog.Create("pricing.auto-pricing.view", "Ver Auto Pricing", "Permite consultar decisiones y resultados de Auto Pricing."),
            ScopeCatalog.Create("pricing.auto-pricing.calculate", "Calcular Auto Pricing", "Permite calcular y recalcular recomendaciones de Auto Pricing."),
            ScopeCatalog.Create("pricing.auto-pricing.apply", "Aplicar Auto Pricing", "Permite aplicar el precio sugerido por Auto Pricing a una tarifa."),
            ScopeCatalog.Create("pricing.auto-pricing.override", "Modificar Auto Pricing", "Permite realizar ajustes manuales sobre una decisión de Auto Pricing."),
            ScopeCatalog.Create("pricing.auto-pricing.approve", "Aprobar Auto Pricing", "Permite aprobar una decisión de Auto Pricing."),
            ScopeCatalog.Create("dhole.pricing.rates.view-dashboard", "Pricing · Consultar indicadores", "Autoriza únicamente la acción indicada sobre tarifas."),
            ScopeCatalog.Create("dhole.pricing.rates.view-detail", "Pricing · Consultar detalle", "Autoriza únicamente la acción indicada sobre tarifas."),
            ScopeCatalog.Create("dhole.pricing.rates.view-revisions", "Pricing · Consultar revisiones", "Autoriza únicamente la acción indicada sobre tarifas."),
            ScopeCatalog.Create("dhole.pricing.rates.view-report-template", "Pricing · Consultar plantilla", "Autoriza únicamente la acción indicada sobre tarifas."),
            ScopeCatalog.Create("dhole.pricing.rates.view-usd-crc", "Pricing · Consultar USD/CRC", "Autoriza únicamente la acción indicada sobre tarifas."),
            ScopeCatalog.Create("dhole.pricing.rates.view-eur-usd", "Pricing · Consultar EUR/USD", "Autoriza únicamente la acción indicada sobre tarifas."),
            ScopeCatalog.Create("dhole.pricing.rates.create-group", "Pricing · Crear grupo", "Autoriza únicamente la acción indicada sobre tarifas."),
            ScopeCatalog.Create("dhole.pricing.rates.view-group", "Pricing · Consultar grupo", "Autoriza únicamente la acción indicada sobre tarifas."),
            ScopeCatalog.Create("dhole.pricing.rates.select-group", "Pricing · Seleccionar grupo", "Autoriza únicamente la acción indicada sobre tarifas."),
            ScopeCatalog.Create("dhole.pricing.rates.duplicate", "Pricing · Duplicar tarifa", "Autoriza únicamente la acción indicada sobre tarifas."),
            ScopeCatalog.Create("dhole.pricing.rates.reject-margin", "Pricing · Rechazar margen", "Autoriza únicamente la acción indicada sobre tarifas."),
            ScopeCatalog.Create("dhole.pricing.rates.resend-revision", "Pricing · Reenviar revisión", "Autoriza únicamente la acción indicada sobre tarifas."),
            ScopeCatalog.Create("dhole.pricing.rates.retry-acceptance-email", "Pricing · Reintentar correo aceptación", "Autoriza únicamente la acción indicada sobre tarifas."),
            ScopeCatalog.Create("dhole.pricing.rates.resend-acceptance-email", "Pricing · Reenviar correo aceptación", "Autoriza únicamente la acción indicada sobre tarifas."),
        ];
}
