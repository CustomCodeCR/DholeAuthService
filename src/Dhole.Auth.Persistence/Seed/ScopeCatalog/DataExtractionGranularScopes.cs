namespace Dhole.Auth.Persistence.Seed;

internal static class DataExtractionGranularScopes
{
    public static IReadOnlyCollection<ScopeSeedDefinition> All =>
    [
            ScopeCatalog.Create("dhole.data-extraction.queue.view-overview", "DataExtraction · Cola · Consultar resumen", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.data-extraction.queue-jobs.view", "DataExtraction · Cola · Consultar trabajos", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.data-extraction.queue-jobs.retry", "DataExtraction · Cola · Reintentar trabajo", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.data-extraction.email-accounts.view", "DataExtraction · Consultar cuentas", "Autoriza únicamente la operación indicada; asignación explícita."),
            ScopeCatalog.Create("dhole.data-extraction.email-accounts.create", "DataExtraction · Crear cuenta", "Autoriza únicamente la operación indicada; asignación explícita."),
            ScopeCatalog.Create("dhole.data-extraction.email-accounts.edit", "DataExtraction · Editar cuenta", "Autoriza únicamente la operación indicada; asignación explícita."),
            ScopeCatalog.Create("dhole.data-extraction.email-accounts.set-active", "DataExtraction · Activar o inactivar cuenta", "Autoriza únicamente la operación indicada; asignación explícita."),
            ScopeCatalog.Create("dhole.data-extraction.email-accounts.delete", "DataExtraction · Eliminar cuenta", "Autoriza únicamente la operación indicada; asignación explícita."),
            ScopeCatalog.Create("dhole.data-extraction.email-messages.view", "DataExtraction · Consultar correos", "Autoriza únicamente la operación indicada; asignación explícita."),
            ScopeCatalog.Create("dhole.data-extraction.pricing-imports.view-email-source", "DataExtraction · Consultar correo de origen", "Autoriza únicamente la operación indicada; asignación explícita."),
            ScopeCatalog.Create("dhole.data-extraction.email-messages.view-detail", "DataExtraction · Consultar detalle de correo", "Autoriza únicamente la operación indicada; asignación explícita."),
            ScopeCatalog.Create("dhole.data-extraction.email-messages.ignore", "DataExtraction · Ignorar correo", "Autoriza únicamente la operación indicada; asignación explícita."),
            ScopeCatalog.Create("dhole.data-extraction.email-messages.reprocess", "DataExtraction · Reprocesar correo", "Autoriza únicamente la operación indicada; asignación explícita."),
            ScopeCatalog.Create("dhole.data-extraction.email-extractions.send-to-pricing", "DataExtraction · Enviar extracción a Pricing", "Autoriza únicamente la operación indicada; asignación explícita."),
            ScopeCatalog.Create("dhole.data-extraction.email-extractions.view", "DataExtraction · Consultar trabajos de extracción", "Autoriza únicamente la operación indicada; asignación explícita."),
            ScopeCatalog.Create("dhole.data-extraction.tabular.extract", "DataExtraction · Extraer archivo tabular", "Autoriza únicamente la operación indicada; asignación explícita."),
            ScopeCatalog.Create("dhole.data-extraction.documents.analyze", "DataExtraction · Analizar documento logístico", "Autoriza únicamente la operación indicada; asignación explícita."),
            ScopeCatalog.Create("dhole.data-extraction.realtime-access.execution.view", "DataExtraction · Realtime · Consultar ejecución", "Autoriza la recuperación realtime del recurso indicado."),
            ScopeCatalog.Create("dhole.data-extraction.realtime-access.emailjob.view", "DataExtraction · Realtime · Consultar trabajo de correo", "Autoriza la recuperación realtime del recurso indicado."),
            ScopeCatalog.Create("dhole.data-extraction.realtime-access.airequest.view", "DataExtraction · Realtime · Consultar solicitud AI", "Autoriza la recuperación realtime del recurso indicado."),
    ];
}
