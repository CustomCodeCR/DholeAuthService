using System.Security.Claims;
using Dhole.Auth.Api.Authorization;
using Microsoft.AspNetCore.Http;

namespace Dhole.Auth.IntegrationTests;

[TestClass]
public sealed class RouteCatalogAuthorizationTests
{
    [TestMethod]
    [DataRow(true, true, true, true, false, false, true)]
    [DataRow(false, true, true, true, false, false, false)]
    [DataRow(true, false, true, true, false, false, false)]
    [DataRow(true, true, false, true, false, false, false)]
    [DataRow(true, true, true, false, false, false, false)]
    [DataRow(true, true, true, true, true, false, false)]
    [DataRow(true, true, true, true, false, true, false)]
    public void RequiresExactMachineCapability(bool authenticated, bool machine, bool scope, bool target, bool session, bool impersonating, bool expected)
    {
        var claims = new List<Claim>
        {
            new("sub", machine ? "31b0f3f4-9187-4667-b85c-b871ce6399ab" : Guid.NewGuid().ToString()),
            new("scope", scope ? RouteCatalogAuthorization.Scope : "integrations.thirdparty.manage * dhole.auth.internal.*"),
            new("integration_source", "dhole-route-discovery"),
            new("integration_target", target ? "auth" : "config")
        };
        if (session) claims.Add(new("session_id", Guid.NewGuid().ToString()));
        if (impersonating) claims.Add(new("impersonation", "true"));
        var http = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, authenticated ? "jwt" : null)) };
        Assert.AreEqual(expected, RouteCatalogAuthorization.Allows(http));
    }
}
