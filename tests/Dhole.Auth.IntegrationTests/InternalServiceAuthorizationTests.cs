using Dhole.Auth.Api.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace Dhole.Auth.IntegrationTests;

[TestClass]
public sealed class InternalServiceAuthorizationTests
{
    private static IConfiguration Configuration(string mode) => new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["InternalServices:Mode"] = mode,
            ["InternalServices:ServiceKey"] = "legacy-test-key",
            ["InternalServices:Clients:CRM:Key"] = "crm-test-key",
            ["InternalServices:Clients:CRM:Scopes:0"] = InternalServiceAuthorization.CrmUserByUsernameView,
            ["InternalServices:Clients:Config:Key"] = "config-test-key",
            ["InternalServices:Clients:Config:Scopes:0"] = InternalServiceAuthorization.OperationsTeamPermissionsEdit
        }).Build();

    private static int? Check(IConfiguration config, string? key, string scope)
    {
        var request = new DefaultHttpContext().Request;
        if (key is not null) request.Headers["X-Dhole-Service-Key"] = key;
        return (InternalServiceAuthorization.Reject(request, config, scope) as IStatusCodeHttpResult)?.StatusCode;
    }

    [TestMethod]
    public void StrictModeRequiresAnIndividuallyAuthorizedTechnicalCredential()
    {
        var cfg = Configuration("Scoped");
        Assert.IsNull(Check(cfg, "crm-test-key", InternalServiceAuthorization.CrmUserByUsernameView));
        Assert.AreEqual(403, Check(cfg, "crm-test-key", InternalServiceAuthorization.CrmUserView));
        Assert.AreEqual(403, Check(cfg, "crm-test-key", InternalServiceAuthorization.OperationsTeamPermissionsEdit));
        Assert.IsNull(Check(cfg, "config-test-key", InternalServiceAuthorization.OperationsTeamPermissionsEdit));
        Assert.AreEqual(401, Check(cfg, "legacy-test-key", InternalServiceAuthorization.CrmUserView));
        Assert.AreEqual(401, Check(cfg, null, InternalServiceAuthorization.CrmUserView));
        Assert.AreEqual(401, Check(cfg, "unknown", InternalServiceAuthorization.CrmUserView));
    }

    [TestMethod]
    public void CompatibilityModeDoesNotExpandAnIndividuallyScopedCredential()
    {
        var cfg = Configuration("Legacy");
        Assert.IsNull(Check(cfg, "legacy-test-key", InternalServiceAuthorization.CrmUserView));
        Assert.AreEqual(403, Check(cfg, "crm-test-key", InternalServiceAuthorization.CrmUserView));
        cfg["InternalServices:Clients:Config:Key"] = "crm-test-key";
        Assert.AreEqual(401, Check(cfg, "crm-test-key", InternalServiceAuthorization.CrmUserByUsernameView));
        cfg["InternalServices:Clients:Config:Key"] = "legacy-test-key";
        Assert.AreEqual(401, Check(cfg, "legacy-test-key", InternalServiceAuthorization.OperationsTeamPermissionsEdit));
    }

    [TestMethod]
    public void InvalidModeAndRevokedScopeFailClosed()
    {
        var cfg = Configuration("Scoped");
        cfg["InternalServices:Clients:CRM:Scopes:0"] = null;
        Assert.AreEqual(403, Check(cfg, "crm-test-key", InternalServiceAuthorization.CrmUserByUsernameView));
        cfg["InternalServices:Mode"] = "typo";
        Assert.AreEqual(503, Check(cfg, "crm-test-key", InternalServiceAuthorization.CrmUserByUsernameView));
    }
    [TestMethod]
    public void SellerClaimsCannotAuthorizeBackendExecutiveLookupWithoutTechnicalCredential()
    {
        var cfg = Configuration("Scoped");
        cfg["InternalServices:Clients:CRM:Scopes:1"] = InternalServiceAuthorization.CrmUserView;
        var context = new DefaultHttpContext();
        context.User = new System.Security.Claims.ClaimsPrincipal(new System.Security.Claims.ClaimsIdentity(
            [new System.Security.Claims.Claim("scope", "pricing.rate.accept crm.account.read-all")], "test-seller"));
        var denied = InternalServiceAuthorization.Reject(context.Request, cfg, InternalServiceAuthorization.CrmUserView);
        Assert.AreEqual(401, (denied as IStatusCodeHttpResult)?.StatusCode);
        Assert.IsNull(Check(cfg, "crm-test-key", InternalServiceAuthorization.CrmUserView));
        Assert.AreEqual(403, Check(cfg, "crm-test-key", InternalServiceAuthorization.OperationsTeamPermissionsEdit));
    }

}
