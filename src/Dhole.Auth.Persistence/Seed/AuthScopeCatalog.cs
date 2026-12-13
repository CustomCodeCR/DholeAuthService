namespace Dhole.Auth.Persistence.Seed;

internal static class AuthScopeCatalog
{
    public static IReadOnlyCollection<ScopeSeedDefinition> Scopes =>
        [
            .. AuthScopes.All,
            .. ConfigScopes.All,
            .. AuditLogsScopes.All,
            .. PricingScopes.All,
            .. AiScopes.All,
            .. AgentScopes.All,
            .. StorageScopes.All,
            .. MonitoringScopes.All,
            .. ReportsScopes.All,
            .. NotificationsScopes.All,
            .. DataExtractionGranularScopes.All,
            .. ContentScopes.All,
            .. DynamicsScopes.All,
            .. ThirdPartyScopes.All,
            .. WebhookScopes.All,
            .. CrmScopes.All,
            .. SrmScopes.All,
            .. OperationsScopes.All,
            .. AnalyticsScopes.All,
            .. CourierScopes.All,
        ];
}
