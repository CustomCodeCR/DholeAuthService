namespace Dhole.Auth.Persistence.Seed;

internal static class AnalyticsScopes
{
    public static IReadOnlyCollection<ScopeSeedDefinition> All =>
    [
        ScopeCatalog.Create("analytics.dashboard.view", "Consultar Analytics", "Permite consultar el estado autorizado de Analytics; no concede acceso a datos de otros módulos."),
    ];
}
