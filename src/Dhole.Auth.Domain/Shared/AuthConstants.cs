namespace Dhole.Auth.Domain.Shared;

public static class AuthConstants
{
    public const string ServiceName = "Auth";

    public static class SystemRoles
    {
        public const string Administrator = "Administrador";
        public const string SuperUser = "SuperUsuario";
        public const string Pricing = "Pricing";
        public const string Marketing = "Mercadeo";
    }

    public static class Scopes
    {
        public const string ViewOperationsQuoteFinancialDetail = "dhole.operations.quotes.view-financial-detail";
        public const string ManageOperationsUrgency = "dhole.operations.cases.manage-urgency";

        // Users
        public const string UserCreate = "auth.users.create";
        public const string UserView = "auth.users.view";
        public const string UserProfileView = "auth.users.profile.view";
        public const string UserUpdate = "auth.users.update";
        public const string UserDelete = "auth.users.delete";
        public const string UserSetActive = "auth.users.set-active";
        public const string UserSetLocked = "auth.users.set-locked";
        public const string UserChangePassword = "auth.users.change-password";
        public const string UserSendCredentials = "auth.users.send-credentials";
        public const string UserImpersonate = "auth.users.impersonate";

        // User roles
        public const string UserRoleAssign = "auth.users.roles.assign";
        public const string UserRoleRevoke = "auth.users.roles.revoke";

        // User scopes
        public const string UserScopeAssign = "auth.users.scopes.assign";
        public const string UserScopeRevoke = "auth.users.scopes.revoke";

        // Roles
        public const string RoleCreate = "auth.roles.create";
        public const string RoleView = "auth.roles.view";
        public const string RoleUpdate = "auth.roles.update";
        public const string RoleDelete = "auth.roles.delete";
        public const string RoleSetActive = "auth.roles.set-active";

        // Role scopes
        public const string RoleScopeAssign = "auth.roles.scopes.assign";
        public const string RoleScopeRevoke = "auth.roles.scopes.revoke";

        // Scopes
        public const string ScopeView = "auth.scopes.view";

        // Sessions
        public const string SessionView = "auth.sessions.view";
        public const string SessionRevoke = "auth.sessions.revoke";
        public const string SessionRevokeAll = "auth.sessions.revoke-all";

        // Auth actions
        public const string RefreshToken = "auth.refresh-token";

        // Superuser maintenance
        public const string DatabaseMaintenanceManage = "auth.database-maintenance.manage";
    }
}
