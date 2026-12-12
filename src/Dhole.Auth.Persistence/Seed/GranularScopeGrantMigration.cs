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
        };
}
