using Dhole.Auth.Api.Endpoints;

namespace Dhole.Auth.IntegrationTests;

[TestClass]
public sealed class OwnPasswordAuthorizationTests
{
    [TestMethod]
    [DataRow(false, false, false)]
    [DataRow(false, true, true)]
    [DataRow(true, false, true)]
    [DataRow(true, true, true)]
    public void MandatoryPasswordRecoveryOrExplicitPermission(bool mandatory, bool scope, bool expected)
    {
        Assert.AreEqual(expected, AuthEndpoints.CanChangeOwnPassword(mandatory, scope));
    }
}
