using Dhole.Auth.Api.Extensions;

namespace Dhole.Auth.Api.Authorization;

// Exact machine capability: no role, wildcard, or legacy management bypass.
public static class RouteCatalogAuthorization
{
    public const string Scope = "dhole.auth.internal.third-party-route-catalog.view";
    private static readonly Guid GatewayDiscoveryId = Guid.Parse("31b0f3f4-9187-4667-b85c-b871ce6399ab");

    public static bool Allows(HttpContext http) =>
        http.User.Identity?.IsAuthenticated == true &&
        http.GetCurrentUserId() == GatewayDiscoveryId &&
        http.GetCurrentSessionId() is null &&
        !http.IsImpersonating() &&
        http.User.HasClaim("integration_source", "dhole-route-discovery") &&
        http.User.HasClaim("integration_target", "auth") &&
        http.User.Claims.Where(c => c.Type is "scope" or "scp" or "scopes")
            .SelectMany(c => c.Value.Split([' ', ',', ';'], StringSplitOptions.RemoveEmptyEntries))
            .Contains(Scope, StringComparer.Ordinal);
}
