using Dhole.Auth.Application.Abstractions.Permissions;
using Dhole.Auth.Domain.Shared;

namespace Dhole.Auth.Application.Permissions;

public sealed class EffectivePermissionService(
    IAuthPermissionReadRepository permissionReadRepository
) : IEffectivePermissionService
{
    public async Task<EffectivePermissions> GetAsync(
        Guid userId,
        CancellationToken cancellationToken = default
    )
    {
        var data = await permissionReadRepository.GetUserPermissionDataAsync(
            userId,
            cancellationToken
        );

        if (data is null || !data.IsActive || data.IsLocked)
        {
            return new EffectivePermissions(userId, [], [], [], []);
        }

        var comparer = StringComparer.OrdinalIgnoreCase;
        var scopes = data.ActiveRoles.Contains(AuthConstants.SystemRoles.SuperUser, comparer)
            ? await permissionReadRepository.GetAllActiveScopeCodesAsync(cancellationToken)
            : data.DirectScopes.Concat(data.RoleScopes).Concat(data.TeamScopes ?? []);
        var effectiveScopes = scopes.ToHashSet(comparer);
        var urgency = AuthConstants.Scopes.ManageOperationsUrgency;
        string[] urgencyRoles = ["Jefe Operaciones", "Supervisor Operaciones", "SuperAdmin", AuthConstants.SystemRoles.SuperUser, "SuperUser"];
        if (data.ActiveRoles.Intersect(urgencyRoles, comparer).Any())
            effectiveScopes.Add(urgency);
        else
            effectiveScopes.Remove(urgency);

        return new EffectivePermissions(
            data.UserId,
            data.ActiveRoles,
            data.DirectScopes,
            data.RoleScopes,
            effectiveScopes.OrderBy(x => x).ToArray(),
            data.TeamScopes ?? []
        );
    }
}
