namespace Dhole.Auth.Persistence.Seed;

internal static class DataExtractionGranularScopes
{
    public static IReadOnlyCollection<ScopeSeedDefinition> All =>
    [
            ScopeCatalog.Create("dhole.data-extraction.queue.view-overview", "DataExtraction · Cola · Consultar resumen", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.data-extraction.queue-jobs.view", "DataExtraction · Cola · Consultar trabajos", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.data-extraction.queue-jobs.retry", "DataExtraction · Cola · Reintentar trabajo", "Autoriza únicamente la operación indicada."),
    ];
}
