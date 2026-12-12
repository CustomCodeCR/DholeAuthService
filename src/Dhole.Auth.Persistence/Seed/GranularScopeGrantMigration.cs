namespace Dhole.Auth.Persistence.Seed;

// Migration source scopes are retained until all old consumers have been audited.
internal static class GranularScopeGrantMigration
{
    public static IReadOnlyDictionary<string, string[]> ExistingGrants { get; } =
        new Dictionary<string, string[]>
        {
            ["notifications.messages.view"] = ["dhole.notifications.templates.view", "dhole.notifications.templates.view-detail"],
            ["notifications.templates.manage"] = ["dhole.notifications.templates.create", "dhole.notifications.templates.edit", "dhole.notifications.templates.set-active", "dhole.notifications.templates.delete"],
            ["ai.execution.view"] = ["dhole.data-extraction.queue.view-overview", "dhole.data-extraction.queue-jobs.view"],
            ["ai.execution.cancel"] = ["dhole.data-extraction.queue-jobs.retry"],
            ["reports.templates.view"] = ["dhole.reports.templates.view", "dhole.reports.templates.view-by-code", "dhole.reports.templates.view-detail", "dhole.reports.templates.download-preview", "dhole.reports.templates.render-preview"],
            ["reports.templates.create"] = ["dhole.reports.templates.create"],
            ["reports.templates.update"] = ["dhole.reports.templates.edit"],
            ["reports.templates.delete"] = ["dhole.reports.templates.delete"],
            ["reports.reports.generate"] = ["dhole.reports.reports.generate", "dhole.reports.reports.generate-by-code"],
            ["content.signatures.view"] = ["dhole.content.signatures.view", "dhole.content.signatures.view-detail", "dhole.content.signatures.subscribe"],
            ["content.signatures.create"] = ["dhole.content.signatures.create"],
            ["content.signatures.edit"] = ["dhole.content.signatures.edit"],
            ["content.signatures.delete"] = ["dhole.content.signatures.delete"],
            ["auditlogs.events.view"] = ["dhole.auditlogs.events.view", "dhole.auditlogs.events.view-summary", "dhole.auditlogs.events.view-detail", "dhole.auditlogs.correlation-history.view"],
            ["auditlogs.entity-history.view"] = ["dhole.auditlogs.entity-history.view"],
            ["auditlogs.user-history.view"] = ["dhole.auditlogs.user-history.view"],
            ["pricing.rate.view"] = ["dhole.auditlogs.pricing-rate-history.view"],
            ["config.catalog-groups.view"] = ["dhole.config.catalog-groups.view", "dhole.config.catalog-groups.view-detail"],
            ["config.catalog-selects.view"] = ["dhole.config.catalog-groups.select"],
            ["config.catalog-groups.create"] = ["dhole.config.catalog-groups.create"],
            ["config.catalog-groups.update"] = ["dhole.config.catalog-groups.edit"],
            ["config.catalog-groups.set-active"] = ["dhole.config.catalog-groups.set-active"],
            ["config.catalog-groups.delete"] = ["dhole.config.catalog-groups.delete"],
            ["config.catalog-items.view"] = ["dhole.config.catalog-items.view", "dhole.config.catalog-items.view-by-group", "dhole.config.catalog-items.view-detail"],
            ["config.catalog-items.validate"] = ["dhole.config.catalog-items.validate"],
            ["config.catalog-items.create"] = ["dhole.config.catalog-items.create", "dhole.config.catalog-items.create-for-group"],
            ["config.catalog-items.update"] = ["dhole.config.catalog-items.edit"],
            ["config.catalog-items.set-active"] = ["dhole.config.catalog-items.set-active"],
            ["config.catalog-items.change-sort-order"] = ["dhole.config.catalog-items.change-sort-order"],
            ["config.catalog-items.delete"] = ["dhole.config.catalog-items.delete"],
            ["storage.files.view"] = ["dhole.storage.files.view", "dhole.storage.files.view-summary", "dhole.storage.files.view-detail", "dhole.storage.files.view-by-entity"],
            ["storage.files.version"] = ["dhole.storage.versions.create", "dhole.storage.versions.set-current"],
            ["storage.files.delete"] = ["dhole.storage.files.delete"],
            ["storage.providers.view"] = ["dhole.storage.providers.view", "dhole.storage.providers.view-detail"],
            ["storage.providers.create"] = ["dhole.storage.providers.create"],
            ["storage.providers.update"] = ["dhole.storage.providers.edit"],
            ["storage.providers.set-active"] = ["dhole.storage.providers.set-active"],
        };
}
