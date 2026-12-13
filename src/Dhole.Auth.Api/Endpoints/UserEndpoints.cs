using Dhole.Auth.Persistence.DbContexts;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Dhole.Auth.Domain.Shared;
using CustomCodeFramework.Api.Responses;
using CustomCodeFramework.Core.Pagination;
using CustomCodeFramework.Cqrs.Dispatching;
using Dhole.Auth.Api.Authorization;
using Dhole.Auth.Api.Extensions;
using Dhole.Auth.Application.Users.AssignRolesToUser;
using Dhole.Auth.Application.Users.AssignScopesToUser;
using Dhole.Auth.Application.Users.ChangeUserPassword;
using Dhole.Auth.Application.Users.CreateUser;
using Dhole.Auth.Application.Users.DeleteUser;
using Dhole.Auth.Application.Users.GetUserPermissions;
using Dhole.Auth.Application.Users.GetUserRoles;
using Dhole.Auth.Application.Users.GetUsers;
using Dhole.Auth.Application.Users.GetUserScopes;
using Dhole.Auth.Application.Users.IssueUserCredentials;
using Dhole.Auth.Application.Users.RevokeRolesFromUser;
using Dhole.Auth.Application.Users.RevokeScopesFromUser;
using Dhole.Auth.Application.Users.SetUserActive;
using Dhole.Auth.Application.Users.SetUserLocked;
using Dhole.Auth.Application.Users.UpdateUser;
using Dhole.Auth.Contracts.Users;
using Dhole.Auth.Domain.Users.Enums;

namespace Dhole.Auth.Api.Endpoints;

public static class UserEndpoints
{
    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth/users").WithTags("Users").RequireAuthorization();

        // F6.04: check existence/permissions without returning identity data.
        // Gateway delegates the original bearer on subscribe AND each delivery.
        group.MapGet("/{userId:guid}/realtime-access", async (
            Guid userId, HttpContext http, Microsoft.AspNetCore.Authorization.IAuthorizationService authorization,
            ServiceDbContext db, CancellationToken cancellationToken) =>
        {
            // Ordinary users may receive invalidations of their own profile.
            // Other users and impersonated sessions require the separate administrative resource permission.
            if (http.GetCurrentUserId() != userId || http.IsImpersonating())
            {
                var allowed = await authorization.AuthorizeAsync(http.User, null,
                    $"Scope:{GranularIdentityScopeNames.UsersRealtimeAccessOthers}");
                if (!allowed.Succeeded) return Results.Forbid();
            }
            var visible = await db.Users.AsNoTracking()
                .AnyAsync(x => x.Id == userId && !x.IsDeleted, cancellationToken);
            return visible ? Results.Ok() : Results.NotFound();
        }).RequireScope(GranularIdentityScopeNames.UsersRealtimeAccess);


        group.MapGet(
            "/",
            async (
                int pageNumber,
                int pageSize,
                string? search,
                bool? isActive,
                bool? isLocked,
                IQueryDispatcher dispatcher,
                CancellationToken cancellationToken
            ) =>
            {
                var result = await dispatcher.DispatchAsync(
                    new GetUsersQuery(
                        PageRequest.Create(pageNumber, pageSize),
                        search,
                        isActive,
                        isLocked
                    ),
                    cancellationToken
                );

                return EndpointResults.FromPaged(result);
            }
        ).RequireScope(GranularIdentityScopeNames.UsersView);

        // Administrative read only; the owner-only profile routes remain unchanged.
        group.MapGet("/{userId:guid}/profile", async (
            Guid userId, HttpContext http, ServiceDbContext db, CancellationToken ct) =>
        {
            http.Response.Headers["Cache-Control"] = "private, no-store";
            if (http.IsImpersonating()) return Results.Forbid();
            if (!await db.Users.AsNoTracking().AnyAsync(x => x.Id == userId && !x.IsDeleted, ct))
                return Results.NotFound();

            return await UserProfileEndpoints.ReadProfileAsync(db, userId, ct);
        }).RequireScope(AuthScopeNames.UsersView).RequireScope(GranularIdentityScopeNames.UsersProfileView);

        group.MapGet(
            "/{userId:guid}/roles",
            async (Guid userId, IQueryDispatcher dispatcher, CancellationToken cancellationToken) =>
            {
                var result = await dispatcher.DispatchAsync(
                    new GetUserRolesQuery(userId),
                    cancellationToken
                );

                return Results.Ok(ApiResponse<IReadOnlyCollection<UserRoleDto>>.Ok(result));
            }
        ).RequireScope(GranularIdentityScopeNames.UsersRolesView);

        group.MapGet(
            "/{userId:guid}/scopes",
            async (Guid userId, IQueryDispatcher dispatcher, CancellationToken cancellationToken) =>
            {
                var result = await dispatcher.DispatchAsync(
                    new GetUserScopesQuery(userId),
                    cancellationToken
                );

                return Results.Ok(ApiResponse<IReadOnlyCollection<UserScopeDto>>.Ok(result));
            }
        ).RequireScope(GranularIdentityScopeNames.UsersScopesView);

        group.MapGet(
            "/{userId:guid}/permissions",
            async (Guid userId, IQueryDispatcher dispatcher, CancellationToken cancellationToken) =>
            {
                var result = await dispatcher.DispatchAsync(
                    new GetUserPermissionsQuery(userId),
                    cancellationToken
                );

                return Results.Ok(ApiResponse<UserPermissionsDto>.Ok(result));
            }
        ).RequireScope(GranularIdentityScopeNames.UsersPermissionsView);

        group.MapPost(
            "/",
            async (
                CreateUserRequest request,
                ICommandDispatcher dispatcher,
                HttpContext httpContext,
                CancellationToken cancellationToken
            ) =>
            {
                if (!TryParseUserType(request.UserType, out var userType))
                {
                    return Results.BadRequest(
                        ApiErrorResponse.Create(
                            "Auth.InvalidUserType",
                            "El tipo de usuario no es válido. Use Internal o External.",
                            httpContext.TraceIdentifier
                        )
                    );
                }

                var result = await dispatcher.DispatchAsync(
                    new CreateUserCommand(
                        request.UserName,
                        request.Email,
                        request.DisplayName,
                        userType,
                        request.Password,
                        httpContext.GetCurrentUserId(),
                        request.Systems
                    ),
                    cancellationToken
                );

                return EndpointResults.FromResult(result, httpContext);
            }
        ).AddEndpointFilter(HandleIdentityConflictAsync).RequireScope(GranularIdentityScopeNames.UsersCreate);

        group.MapPut(
            "/{userId:guid}",
            async (
                Guid userId,
                UpdateUserRequest request,
                ICommandDispatcher dispatcher,
                HttpContext httpContext,
                CancellationToken cancellationToken
            ) =>
            {
                var result = await dispatcher.DispatchAsync(
                    new UpdateUserCommand(
                        userId,
                        request.UserName,
                        request.Email,
                        request.DisplayName,
                        httpContext.GetCurrentUserId(),
                        request.Systems
                    ),
                    cancellationToken
                );

                return EndpointResults.FromResult(result, httpContext);
            }
        ).AddEndpointFilter(HandleIdentityConflictAsync).RequireScope(GranularIdentityScopeNames.UsersEdit);

        group.MapPatch(
            "/{userId:guid}/password",
            async (
                Guid userId,
                ChangeUserPasswordRequest request,
                ICommandDispatcher dispatcher,
                HttpContext httpContext,
                CancellationToken cancellationToken
            ) =>
            {
                var result = await dispatcher.DispatchAsync(
                    new ChangeUserPasswordCommand(userId, request.Password, httpContext.GetCurrentUserId()),
                    cancellationToken
                );

                return EndpointResults.FromResult(result, httpContext);
            }
        ).RequireScope(GranularIdentityScopeNames.UsersChangePassword);

        group.MapPost(
            "/{userId:guid}/access-credentials",
            async (
                Guid userId,
                ICommandDispatcher dispatcher,
                HttpContext httpContext,
                CancellationToken cancellationToken
            ) =>
            {
                var result = await dispatcher.DispatchAsync(
                    new IssueUserCredentialsCommand(userId, httpContext.GetCurrentUserId()),
                    cancellationToken
                );

                return EndpointResults.FromResult(result, httpContext);
            }
        ).RequireScope(GranularIdentityScopeNames.UsersSendCredentials);

        group.MapPatch(
            "/{userId:guid}/active",
            async (
                Guid userId,
                SetUserActiveRequest request,
                ICommandDispatcher dispatcher,
                HttpContext httpContext,
                CancellationToken cancellationToken
            ) =>
            {
                var result = await dispatcher.DispatchAsync(
                    new SetUserActiveCommand(userId, request.IsActive, httpContext.GetCurrentUserId()),
                    cancellationToken
                );

                return EndpointResults.FromResult(result, httpContext);
            }
        ).RequireScope(GranularIdentityScopeNames.UsersSetActive);

        group.MapPatch(
            "/{userId:guid}/locked",
            async (
                Guid userId,
                SetUserLockedRequest request,
                ICommandDispatcher dispatcher,
                HttpContext httpContext,
                CancellationToken cancellationToken
            ) =>
            {
                var result = await dispatcher.DispatchAsync(
                    new SetUserLockedCommand(userId, request.IsLocked, request.Reason, httpContext.GetCurrentUserId()),
                    cancellationToken
                );

                return EndpointResults.FromResult(result, httpContext);
            }
        ).RequireScope(GranularIdentityScopeNames.UsersSetLocked);

        group.MapDelete(
            "/{userId:guid}",
            async (
                Guid userId,
                ICommandDispatcher dispatcher,
                HttpContext httpContext,
                CancellationToken cancellationToken
            ) =>
            {
                var result = await dispatcher.DispatchAsync(
                    new DeleteUserCommand(userId, httpContext.GetCurrentUserId()),
                    cancellationToken
                );

                return EndpointResults.FromResult(result, httpContext);
            }
        ).RequireScope(GranularIdentityScopeNames.UsersDelete);

        group.MapPost(
            "/{userId:guid}/roles",
            async (
                Guid userId,
                UserBulkRoleRequest request,
                ICommandDispatcher dispatcher,
                HttpContext httpContext,
                CancellationToken cancellationToken
            ) =>
            {
                var result = await dispatcher.DispatchAsync(
                    new AssignRolesToUserCommand(userId, request.RoleIds, httpContext.GetCurrentUserId()),
                    cancellationToken
                );

                return EndpointResults.FromResult(result, httpContext);
            }
        ).RequireScope(GranularIdentityScopeNames.UsersRolesAssign);

        group.MapPost(
            "/{userId:guid}/roles/revoke",
            async (
                Guid userId,
                UserBulkRoleRequest request,
                ICommandDispatcher dispatcher,
                HttpContext httpContext,
                CancellationToken cancellationToken
            ) =>
            {
                var result = await dispatcher.DispatchAsync(
                    new RevokeRolesFromUserCommand(userId, request.RoleIds, httpContext.GetCurrentUserId()),
                    cancellationToken
                );

                return EndpointResults.FromResult(result, httpContext);
            }
        ).RequireScope(GranularIdentityScopeNames.UsersRolesRevoke);

        group.MapPost(
            "/{userId:guid}/scopes",
            async (
                Guid userId,
                UserBulkScopeRequest request,
                ICommandDispatcher dispatcher,
                HttpContext httpContext,
                CancellationToken cancellationToken
            ) =>
            {
                var result = await dispatcher.DispatchAsync(
                    new AssignScopesToUserCommand(userId, request.ScopeIds, httpContext.GetCurrentUserId()),
                    cancellationToken
                );

                return EndpointResults.FromResult(result, httpContext);
            }
        ).RequireScope(GranularIdentityScopeNames.UsersScopesAssign);

        group.MapPost(
            "/{userId:guid}/scopes/revoke",
            async (
                Guid userId,
                UserBulkScopeRequest request,
                ICommandDispatcher dispatcher,
                HttpContext httpContext,
                CancellationToken cancellationToken
            ) =>
            {
                var result = await dispatcher.DispatchAsync(
                    new RevokeScopesFromUserCommand(userId, request.ScopeIds, httpContext.GetCurrentUserId()),
                    cancellationToken
                );

                return EndpointResults.FromResult(result, httpContext);
            }
        ).RequireScope(GranularIdentityScopeNames.UsersScopesRevoke);

        return app;
    }

    // Preserve the existing validation response even if two requests race past the pre-check.
    private static async ValueTask<object?> HandleIdentityConflictAsync(
        EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        try
        {
            return await next(context);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
            { SqlState: PostgresErrorCodes.UniqueViolation, SchemaName: "auth", TableName: "Users",
              ConstraintName: "IX_Users_email" or "IX_Users_user_name" })
        {
            var postgres = (PostgresException)ex.InnerException!;
            var error = postgres.ConstraintName == "IX_Users_email"
                ? AuthErrors.EmailAlreadyExists : AuthErrors.UserNameAlreadyExists;
            return Results.BadRequest(ApiErrorResponse.Create(
                error.Code, error.Message, context.HttpContext.TraceIdentifier));
        }
    }

    private static bool TryParseUserType(string? value, out UserType userType)
    {
        userType = default;

        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        return Enum.TryParse(value.Trim(), ignoreCase: true, out userType);
    }

    private sealed record CreateUserRequest(
        string UserName,
        string Email,
        string DisplayName,
        string UserType,
        string Password,
        IReadOnlyCollection<string>? Systems = null
    );

    private sealed record UpdateUserRequest(string UserName, string Email, string DisplayName, IReadOnlyCollection<string>? Systems = null);

    private sealed record ChangeUserPasswordRequest(string Password);

    private sealed record SetUserActiveRequest(bool IsActive);

    private sealed record SetUserLockedRequest(bool IsLocked, string? Reason);

    private sealed record UserBulkRoleRequest(IReadOnlyCollection<Guid> RoleIds);

    private sealed record UserBulkScopeRequest(IReadOnlyCollection<Guid> ScopeIds);
}
