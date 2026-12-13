namespace Dhole.Auth.Persistence.Seed;

// Explicit, editable direct grants for the four formerly authenticated-only inbox actions.
// No administrator, history, message creation or realtime resource grants are implied.
internal static class NotificationInboxInitialGrants
{
    public static readonly string[] Codes =
    [
        "dhole.notifications.inbox.view",
        "dhole.notifications.inbox.unread-count.view",
        "dhole.notifications.inbox.mark-read",
        "dhole.notifications.inbox.mark-all-read",
    ];
}
