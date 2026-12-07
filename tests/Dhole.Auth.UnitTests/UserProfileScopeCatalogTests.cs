using System.Collections;
using System.Reflection;
using Dhole.Auth.Domain.Shared;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class UserProfileScopeCatalogTests
{
    [TestMethod]
    public void AdministrativeProfileReadHasSeparateUniqueScope()
    {
        var catalog = typeof(DatabaseSeeder).Assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var codes = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).ToArray();
        Assert.AreEqual("auth.users.profile.view", AuthConstants.Scopes.UserProfileView);
        Assert.AreEqual(1, codes.Count(x => x == AuthConstants.Scopes.UserProfileView));
        Assert.AreNotEqual(AuthConstants.Scopes.UserView, AuthConstants.Scopes.UserProfileView);
    }
}
