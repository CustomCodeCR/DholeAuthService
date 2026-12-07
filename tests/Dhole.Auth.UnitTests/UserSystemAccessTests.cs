using Dhole.Auth.Domain.Shared;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class UserSystemAccessTests
{
    [TestMethod]
    public void GrantsAreIndependentAndClosed()
    {
        Assert.IsTrue(UserSystemAccess.TryParse(["erp", "courier"], out var mask));
        Assert.IsTrue(UserSystemAccess.Allows(mask, "erp"));
        Assert.IsTrue(UserSystemAccess.Allows(mask, "courier"));
        Assert.IsFalse(UserSystemAccess.Allows(mask, "cloud"));
        Assert.IsFalse(UserSystemAccess.Allows(mask, "x4"));
        Assert.IsFalse(UserSystemAccess.TryParse(["unknown"], out _));
        Assert.IsFalse(UserSystemAccess.TryParse(["erp", "erp"], out _));
        Assert.IsTrue(UserSystemAccess.TryParse([], out var none));
        Assert.AreEqual(0, none);
    }
}
