using System.Security.Claims;
using Dhole.Auth.Domain.Shared;
using Dhole.Auth.Infrastructure.Authentication;

namespace Dhole.Auth.IntegrationTests;

[TestClass]
public sealed class JwtPermissionSnapshotTests
{
    private const string Create = "dhole.operations.consolidation-itineraries.create";
    private const string Edit = "dhole.operations.consolidation-itineraries.edit";
    private static ClaimsPrincipal Principal(params Claim[] claims) => new(new ClaimsIdentity(claims, "test"));

    [TestMethod]
    public void RevokedInheritedGrantOrNewGrantRequiresFreshToken()
    {
        var user = Principal(new Claim("role", "Operativo"), new Claim("scope", Create + " " + Edit));
        Assert.IsTrue(JwtPermissionSnapshot.Matches(user, ["Operativo"], [Create, Edit]));
        Assert.IsFalse(JwtPermissionSnapshot.Matches(user, ["Operativo"], [Create]));
        Assert.IsFalse(JwtPermissionSnapshot.Matches(user, ["Operativo"], [Create, Edit, "dhole.operations.itinerary.view"]));
        Assert.IsFalse(JwtPermissionSnapshot.Matches(user, ["Supervisor Operativo"], [Create, Edit]));
    }

    [TestMethod]
    public void QuoteFinancialGrantMustMatchTheEffectiveUsersCurrentPermissions()
    {
        const string grant = AuthConstants.Scopes.ViewOperationsQuoteFinancialDetail;
        var user = Principal(new Claim("scope", "operations.case.read " + grant));
        Assert.IsTrue(JwtPermissionSnapshot.Matches(user, [], ["operations.case.read", grant]));
        Assert.IsFalse(JwtPermissionSnapshot.Matches(user, [], ["operations.case.read"]));

        var impersonated = Principal(new Claim("scope", "operations.case.read"),
            new Claim("impersonator_user_id", Guid.NewGuid().ToString()));
        Assert.IsTrue(JwtPermissionSnapshot.Matches(impersonated, [], ["operations.case.read"]));
        Assert.IsFalse(JwtPermissionSnapshot.Matches(impersonated, [], ["operations.case.read", grant]));
    }

    [TestMethod]
    public void CompatibilityDoesNotExpandGranularPermissionsAndActorIsNotEffectiveUser()
    {
        var user = Principal(new Claim("role", "Operativo"), new Claim("scope", Create),
            new Claim("scope", "config.select"), new Claim("scope", "config.catalog-selects.view"),
            new Claim("impersonator_user_id", Guid.NewGuid().ToString()));
        Assert.IsTrue(JwtPermissionSnapshot.Matches(user, ["Operativo"], [Create, "config.select"]));
        Assert.IsFalse(JwtPermissionSnapshot.Matches(user, ["Operativo"], [Create, Edit, "config.select"]));
        Assert.IsFalse(JwtPermissionSnapshot.Matches(user, ["SuperAdmin"], [Create, "config.select"]));
    }
}
