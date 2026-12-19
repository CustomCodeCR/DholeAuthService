using System.Security.Cryptography;
using System.Text;

namespace Dhole.Auth.Api.Authorization;

/// <summary>Technical permissions are deliberately separate from user/role grants.
/// Scoped credentials use the existing service-key header; no caller-supplied scope is trusted.</summary>
public static class InternalServiceAuthorization
{
    public const string CrmUserView = "dhole.auth.internal.crm-users.view-detail";
    public const string CrmDirectoryView = "dhole.auth.internal.crm-users.directory.view";
    public const string CrmUserByUsernameView = "dhole.auth.internal.crm-users.view-by-username";
    public const string PricingRecipientsView = "dhole.auth.internal.pricing-notification-recipients.view";
    public const string PricingSellersView = "dhole.auth.internal.pricing-sellers.view";
    public const string PricingExecutivesView = "dhole.auth.internal.pricing-sales-executives.view";
    public const string PricingUsersView = "dhole.auth.internal.pricing-users.view";
    public const string OperationsEligibilityView = "dhole.auth.internal.operations-users.eligibility.view";
    public const string OperationsAuditActorsView = "dhole.auth.internal.operations-audit-actors.view";
    public const string OperationsTeamPermissionsEdit = "dhole.auth.internal.operations-team-permissions.edit";

    // Compatibility mode is temporary: configure distinct client credentials and
    // switch Mode to Scoped only after all callers have migrated. Unknown modes fail closed.
    public static IResult? Reject(HttpRequest request, IConfiguration configuration, string requiredScope)
    {
        var mode = configuration["InternalServices:Mode"]?.Trim() ?? "Legacy";
        if (mode is not ("Legacy" or "Scoped"))
            return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);

        var header = configuration["InternalServices:HeaderName"]?.Trim();
        if (string.IsNullOrEmpty(header)) header = "X-Dhole-Service-Key";
        if (!request.Headers.TryGetValue(header, out var values) || values.Count != 1)
            return Results.Unauthorized();
        var supplied = values[0]?.Trim();
        if (string.IsNullOrEmpty(supplied)) return Results.Unauthorized();

        var legacy = configuration["InternalServices:ServiceKey"]?.Trim();
        var clients = configuration.GetSection("InternalServices:Clients").GetChildren()
            .Where(client => Matches(client["Key"]?.Trim(), supplied)).ToArray();
        // Ambiguous or reused credentials must never silently expand access.
        if (clients.Length > 1 || (clients.Length == 1 && Matches(legacy, supplied)))
            return Results.Unauthorized();

        if (clients.Length == 1)
        {
            var permitted = clients[0].GetSection("Scopes").GetChildren()
                .Any(scope => string.Equals(scope.Value?.Trim(), requiredScope, StringComparison.Ordinal));
            return permitted ? null : Results.StatusCode(StatusCodes.Status403Forbidden);
        }

        return mode == "Legacy" && Matches(legacy, supplied) ? null : Results.Unauthorized();
    }

    private static bool Matches(string? expected, string supplied)
    {
        if (string.IsNullOrEmpty(expected)) return false;
        // Compare fixed-size digests so credential length is not a comparison shortcut.
        return CryptographicOperations.FixedTimeEquals(
            SHA256.HashData(Encoding.UTF8.GetBytes(expected)),
            SHA256.HashData(Encoding.UTF8.GetBytes(supplied)));
    }
}
