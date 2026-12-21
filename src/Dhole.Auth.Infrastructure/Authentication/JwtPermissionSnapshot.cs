using System.Security.Claims;

namespace Dhole.Auth.Infrastructure.Authentication;

/// <summary>Compare the delegated JWT's grants with the current effective permissions.
/// Do not turn a granular action into a legacy aggregate permission.</summary>
public static class JwtPermissionSnapshot
{
    public static bool Matches(ClaimsPrincipal principal, IEnumerable<string> roles, IEnumerable<string> scopes)
    {
        var signedRoles = principal.Claims.Where(c => c.Type is ClaimTypes.Role or "role" or "roles")
            .SelectMany(c => c.Value.Split([',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var signedScopes = principal.Claims.Where(c => c.Type is "scope" or "scp" or "scopes")
            .SelectMany(c => c.Value.Split([' ', ',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        return signedRoles.SetEquals(roles) &&
            signedScopes.SetEquals(JwtTokenGenerator.ExpandCompatibleScopes(scopes.ToArray()));
    }
}
