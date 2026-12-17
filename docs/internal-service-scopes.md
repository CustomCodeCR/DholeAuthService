# Auth internal service scopes — candidate batch 26

The existing service-key header is retained. Technical credentials must be distinct
per calling service, generated and provisioned through the existing secret-management
channel, never committed to source. Human roles and user JWT scopes cannot grant
these permissions. Configuration shape (values are placeholders, not credentials):

- InternalServices:Mode = Legacy (default during migration) or Scoped (strict).
- InternalServices:Clients:<service>:Key = unique service credential.
- InternalServices:Clients:<service>:Scopes:<index> = exact permission string.

CRM routes: crm-users.view-detail, crm-users.directory.view, crm-users.view-by-username.
Pricing routes: pricing-notification-recipients.view, pricing-sellers.view,
pricing-sales-executives.view, pricing-users.view.
Operations routes: operations-users.eligibility.view, operations-team-permissions.edit.
Every permission above is prefixed with dhole.auth.internal.

Verify actual calling services and grant only the routes each invokes.
Deploy Auth candidate in isolated staging in Legacy mode, provision individual
credentials, migrate each caller, validate 401/403 and successful requests, then
switch Auth to Scoped and remove the legacy credential. Roll back through the
approved staging procedure if needed; do not leave Legacy mode enabled as a final
security state. A configured scoped client is never allowed to fall back to legacy.
No realtime contract or Redis stream schema changes in this batch.
Owner resource realtime authorization, reconnection and revocation must still be
validated with Notifications and Gateway before the release can be promoted.

## Pricing acceptance → Operations → CRM

`dhole.crm.internal.operations-acceptance.read` is owned by CRM and applies only to its internal account projection. It is not a user/role grant and must never be seeded into seller or SuperAdmin scopes. CRM's independent call to Auth continues to require the existing `dhole.auth.internal.crm-users.view-detail` capability; do not authorize the accepting seller or grant technical access to Operations team administration.

During migration, the CRM shared-key path requires an explicitly configured active technical reader with the existing crm.operations.acceptance.read grant; a broad human read-all grant alone is insufficient. Never fall back to the seller.
