using CustomCodeFramework.Cqrs.Dispatching;
using Dhole.Auth.Api.Authorization;
using Dhole.Auth.Api.Extensions;
using Dhole.Auth.Application.Auth.Login;
using Dhole.Auth.Application.Auth.RefreshToken;
using Dhole.Auth.Application.Auth.StartImpersonation;
using Dhole.Auth.Application.Auth.StopImpersonation;
using Dhole.Auth.Application.Users.ChangeUserPassword;
using Dhole.Auth.Domain.Shared;
using Dhole.Auth.Persistence.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Dhole.Auth.Api.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Auth");

        group.MapPost(
            "/login",
            async (
                LoginRequest request,
                ICommandDispatcher dispatcher,
                HttpContext httpContext,
                CancellationToken cancellationToken
            ) =>
            {
                var command = new LoginCommand(
                    request.Email,
                    request.Password,
                    httpContext.Connection.RemoteIpAddress?.ToString(),
                    httpContext.Request.Headers.UserAgent.ToString(),
                    request.System ?? "erp"
                );

                var result = await dispatcher.DispatchAsync(command, cancellationToken);

                return result.IsSuccess
                    ? Results.Ok(result.Value)
                    : Results.BadRequest(result.Error);
            }
        );

        // Gateway delegates the original authenticated user session. Never accept
        // a user ID or a grant supplied by the caller as authorization evidence.
        group.MapGet("/system-access/{system}", async (
            string system, HttpContext http, ServiceDbContext db, CancellationToken ct) =>
        {
            http.Response.Headers["Cache-Control"] = "private, no-store";
            var userId = http.GetCurrentUserId();
            var sessionId = http.GetCurrentSessionId();
            if (userId is null || sessionId is null) return Results.Unauthorized();
            var account = await db.Users.AsNoTracking()
                .Where(u => u.Id == userId && u.IsActive && !u.IsLocked && !u.IsDeleted)
                .Select(u => new { u.SystemAccessMask, u.MustChangePassword })
                .SingleOrDefaultAsync(ct);
            if (account is null || !UserSystemAccess.Allows(account.SystemAccessMask, system))
                return Results.Forbid();
            if (account.MustChangePassword)
                return Results.Json(new { code = "Auth.PasswordChangeRequired", message = "Debe cambiar su contraseña temporal." }, statusCode: 403);
            var now = DateTime.UtcNow;
            var activeSession = await db.Sessions.AsNoTracking().AnyAsync(
                s => s.Id == sessionId && s.UserId == userId && !s.IsRevoked && s.ExpiresAt > now, ct);
            return activeSession ? Results.NoContent() : Results.Unauthorized();
        }).RequireAuthorization().RequireScope(GranularIdentityScopeNames.SystemAccessView);

        group.MapPost(
            "/change-password",
            async (
                ChangeOwnPasswordRequest request,
                ICommandDispatcher dispatcher,
                HttpContext httpContext,
                ServiceDbContext db,
                Microsoft.AspNetCore.Authorization.IAuthorizationService authorization,
                CancellationToken cancellationToken
            ) =>
            {
                var currentUserId = httpContext.GetCurrentUserId();
                var sessionId = httpContext.GetCurrentSessionId();
                if (currentUserId is null || sessionId is null)
                    return Results.Unauthorized();
                if (httpContext.IsImpersonating()) return Results.Forbid();

                var account = await db.Users.AsNoTracking()
                    .Where(u => u.Id == currentUserId && u.IsActive && !u.IsLocked && !u.IsDeleted)
                    .Select(u => new { u.MustChangePassword })
                    .SingleOrDefaultAsync(cancellationToken);
                if (account is null) return Results.Forbid();
                var now = DateTime.UtcNow;
                if (!await db.Sessions.AsNoTracking().AnyAsync(s =>
                    s.Id == sessionId && s.UserId == currentUserId && !s.IsRevoked && s.ExpiresAt > now,
                    cancellationToken)) return Results.Unauthorized();

                // A server-verified mandatory password change is a recovery capability,
                // not an administrative grant. Never trust a client flag for this exception.
                var allowed = await authorization.AuthorizeAsync(httpContext.User, null,
                    $"Scope:{GranularIdentityScopeNames.OwnPasswordEdit}");
                if (!CanChangeOwnPassword(account.MustChangePassword, allowed.Succeeded))
                    return Results.Forbid();

                var result = await dispatcher.DispatchAsync(
                    new ChangeUserPasswordCommand(
                        currentUserId.Value,
                        request.Password,
                        currentUserId.Value
                    ),
                    cancellationToken
                );

                return result.IsSuccess
                    ? Results.NoContent()
                    : Results.BadRequest(result.Error);
            }
        ).RequireAuthorization();

        group.MapPost(
            "/impersonation/{userId:guid}",
            async (
                Guid userId,
                ICommandDispatcher dispatcher,
                HttpContext httpContext,
                CancellationToken cancellationToken
            ) =>
            {
                var actorUserId = httpContext.GetCurrentUserId();
                if (actorUserId is null)
                {
                    return Results.Unauthorized();
                }

                if (httpContext.IsImpersonating())
                {
                    return Results.BadRequest(AuthErrors.NestedImpersonationNotAllowed);
                }

                var result = await dispatcher.DispatchAsync(
                    new StartImpersonationCommand(
                        actorUserId.Value,
                        userId,
                        httpContext.Connection.RemoteIpAddress?.ToString(),
                        httpContext.Request.Headers.UserAgent.ToString()
                    ),
                    cancellationToken
                );

                return result.IsSuccess
                    ? Results.Ok(result.Value)
                    : Results.BadRequest(result.Error);
            }
        )
        .RequireAuthorization()
        .RequireScope(GranularIdentityScopeNames.UsersImpersonate);

        group.MapPost(
            "/impersonation/stop",
            async (
                ICommandDispatcher dispatcher,
                HttpContext httpContext,
                CancellationToken cancellationToken
            ) =>
            {
                var currentUserId = httpContext.GetCurrentUserId();
                var sessionId = httpContext.GetCurrentSessionId();
                var impersonatorUserId = httpContext.GetImpersonatorUserId();

                if (
                    currentUserId is null
                    || sessionId is null
                    || impersonatorUserId is null
                    || !httpContext.IsImpersonating()
                )
                {
                    return Results.BadRequest(AuthErrors.NotImpersonating);
                }

                var result = await dispatcher.DispatchAsync(
                    new StopImpersonationCommand(
                        currentUserId.Value,
                        sessionId.Value,
                        impersonatorUserId.Value
                    ),
                    cancellationToken
                );

                return result.IsSuccess
                    ? Results.NoContent()
                    : Results.BadRequest(result.Error);
            }
        ).RequireAuthorization();

        group.MapPost(
            "/refresh",
            async (
                RefreshTokenRequest request,
                ICommandDispatcher dispatcher,
                HttpContext httpContext,
                CancellationToken cancellationToken
            ) =>
            {
                var command = new RefreshTokenCommand(
                    request.RefreshToken,
                    httpContext.Connection.RemoteIpAddress?.ToString(),
                    httpContext.Request.Headers.UserAgent.ToString()
                );

                var result = await dispatcher.DispatchAsync(command, cancellationToken);

                return result.IsSuccess
                    ? Results.Ok(result.Value)
                    : Results.BadRequest(result.Error);
            }
        );

        return app;
    }

    public static bool CanChangeOwnPassword(bool mandatoryChange, bool hasScope) => mandatoryChange || hasScope;

    private sealed record LoginRequest(string Email, string Password, string? System = null);

    private sealed record ChangeOwnPasswordRequest(string Password);

    private sealed record RefreshTokenRequest(string RefreshToken);
}
