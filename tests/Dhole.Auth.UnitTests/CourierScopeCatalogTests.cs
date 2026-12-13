using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class CourierScopeCatalogTests
{
    [TestMethod]
    public void CourierRolesAreLeastPrivilegeAndScopesAreRegistered()
    {
        var catalog = typeof(DatabaseSeeder).Assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var defs = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var codes = defs.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).ToArray();
        var actual = codes.Where(x => x.StartsWith("galago.courier.")).ToArray();
        CollectionAssert.AreEquivalent(new[] { "galago.courier.lockers.view", "galago.courier.lockers.view-detail", "galago.courier.lockers.subscribe", "galago.courier.lockers.download-pdf", "galago.courier.lockers.create", "galago.courier.lockers.lookup-taxpayer", "galago.courier.lockers.edit", "galago.courier.lockers.delete", "galago.courier.lockers.notify", "galago.courier.sequence.view", "galago.courier.sequence.edit", "galago.courier.lockers.import", "galago.courier.lockers.test-notification" }, actual);
        Assert.IsFalse(codes.Any(x => x.StartsWith("courier.miami-locker.")));
        CollectionAssert.AreEquivalent(new[] { "galago.courier.lockers.view", "galago.courier.lockers.view-detail", "galago.courier.lockers.subscribe", "galago.courier.lockers.download-pdf" }, CourierRolePolicy.Grants["Courier Consulta"]);
        Assert.AreEqual(3, CourierRolePolicy.Grants.Count);
        foreach (var grants in CourierRolePolicy.Grants.Values)
            Assert.IsTrue(grants.All(g => actual.Contains(g) && !g.Contains(".sequence.") && !g.EndsWith(".import") && !g.EndsWith(".test-notification")));
        Assert.IsFalse(CourierRolePolicy.Grants["Courier Operativo"].Contains("galago.courier.lockers.notify"));
        Assert.IsFalse(CourierRolePolicy.Grants["Courier Operativo"].Contains("galago.courier.lockers.delete"));
        Assert.IsTrue(CourierRolePolicy.Grants["Courier Supervisor"].Contains("galago.courier.lockers.delete"));
    }
}
