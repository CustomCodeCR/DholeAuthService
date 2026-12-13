namespace Dhole.Auth.Persistence.Seed;

// Explicit, editable direct grants for formerly authenticated-only inbox, hub and shared catalog actions.
// Hub subscriptions still require the original resource-owner ACL; no administrative grants.
internal static class NotificationInboxInitialGrants
{
    public static readonly string[] Codes =
    [
        "dhole.notifications.inbox.view",
        "dhole.notifications.inbox.unread-count.view",
        "dhole.notifications.inbox.mark-read",
        "dhole.notifications.inbox.mark-all-read",
        "dhole.notifications.hub.ticket.create",
        "dhole.notifications.hub.negotiate",
        "dhole.notifications.hub.connect",
        "dhole.notifications.hub.subscribe-resource",
        "dhole.notifications.hub.unsubscribe-resource",
        "dhole.config.catalog-items.select",
        "dhole.config.catalog-items.realtime-access",
        "dhole.auth.version-update-notifications.me.view",
        "dhole.auth.version-update-notifications.me.edit",
        "dhole.auth.users.realtime-access",
        "dhole.auth.profile.view",
        "dhole.auth.profile.preferences.edit",
        "dhole.auth.profile.images.view",
        "dhole.auth.profile.images.edit",
        "dhole.auth.profile.images.delete",
        "dhole.auth.system-access.view",
        "dhole.auth.account.password.edit",
        "dhole.pricing.lcl.view-route-rules",
        "dhole.pricing.lcl.calculate-cargo",
        "dhole.pricing.config.view-catalog",
        "dhole.pricing.config.view-health",
        "dhole.pricing.seller-visibility.view-rate-options",
        "dhole.pricing.rates.view-expired-update-approval",
    ];
}
