namespace Dhole.Auth.Api.Authorization;

internal static class GranularIdentityScopeNames
{
    public const string SystemAccessView = "dhole.auth.system-access.view";
    public const string OwnPasswordEdit = "dhole.auth.account.password.edit";
    public const string ProfileMeView = "dhole.auth.profile.view";
    public const string ProfilePreferencesEdit = "dhole.auth.profile.preferences.edit";
    public const string ProfileImagesView = "dhole.auth.profile.images.view";
    public const string ProfileImagesEdit = "dhole.auth.profile.images.edit";
    public const string ProfileImagesDelete = "dhole.auth.profile.images.delete";
    public const string UsersRealtimeAccess = "dhole.auth.users.realtime-access";
    public const string UsersRealtimeAccessOthers = "dhole.auth.users.realtime-access.others";
    public const string UsersView = "dhole.auth.users.view";
    public const string UsersRolesView = "dhole.auth.users.roles.view";
    public const string UsersScopesView = "dhole.auth.users.scopes.view";
    public const string UsersPermissionsView = "dhole.auth.users.permissions.view";
    public const string UsersCreate = "dhole.auth.users.create";
    public const string UsersEdit = "dhole.auth.users.edit";
    public const string UsersChangePassword = "dhole.auth.users.change-password";
    public const string UsersSendCredentials = "dhole.auth.users.send-credentials";
    public const string UsersSetActive = "dhole.auth.users.set-active";
    public const string UsersSetLocked = "dhole.auth.users.set-locked";
    public const string UsersDelete = "dhole.auth.users.delete";
    public const string UsersRolesAssign = "dhole.auth.users.roles.assign";
    public const string UsersRolesRevoke = "dhole.auth.users.roles.revoke";
    public const string UsersScopesAssign = "dhole.auth.users.scopes.assign";
    public const string UsersScopesRevoke = "dhole.auth.users.scopes.revoke";
    public const string RolesView = "dhole.auth.roles.view";
    public const string RolesSelect = "dhole.auth.roles.select";
    public const string RolesScopesView = "dhole.auth.roles.scopes.view";
    public const string RolesCreate = "dhole.auth.roles.create";
    public const string RolesEdit = "dhole.auth.roles.edit";
    public const string RolesSetActive = "dhole.auth.roles.set-active";
    public const string RolesDelete = "dhole.auth.roles.delete";
    public const string RolesScopesAssign = "dhole.auth.roles.scopes.assign";
    public const string RolesScopesRevoke = "dhole.auth.roles.scopes.revoke";
    public const string ScopesSelect = "dhole.auth.scopes.select";

    public const string SessionsView = "dhole.auth.sessions.view";
    public const string SessionsViewActive = "dhole.auth.sessions.view-active";
    public const string SessionsRevoke = "dhole.auth.sessions.revoke";
    public const string SessionsRevokeAll = "dhole.auth.sessions.revoke-all";
    public const string UsersImpersonate = "dhole.auth.users.impersonate";
    public const string UsersProfileView = "dhole.auth.users.profile.view";
}
