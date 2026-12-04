using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Dhole.Auth.UnitTests;
[TestClass] public sealed class CourierScopeCatalogTests
{
    [TestMethod] public void CourierRolesAreLeastPrivilegeAndScopesAreRegistered()
    {
        var catalog=typeof(DatabaseSeeder).Assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog",true)!;
        var defs=(IEnumerable)catalog.GetProperty("Scopes",BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic)!.GetValue(null)!;
        var actual=defs.Cast<object>().Select(x=>(string)x.GetType().GetProperty("Code")!.GetValue(x)!).Where(x=>x.StartsWith("courier.")).ToArray();
        CollectionAssert.AreEquivalent(new[]{"courier.miami-locker.read","courier.miami-locker.create","courier.miami-locker.update","courier.miami-locker.notify","courier.miami-locker.delete","courier.miami-locker.sequence.read","courier.miami-locker.sequence.manage","courier.miami-locker.import"},actual);
        Assert.AreEqual(3,CourierRolePolicy.Grants.Count);
        foreach(var grants in CourierRolePolicy.Grants.Values)
            Assert.IsTrue(grants.All(g=>actual.Contains(g)&&!g.Contains(".sequence.")&&!g.EndsWith(".import")));
        CollectionAssert.AreEqual(new[]{"courier.miami-locker.read"},CourierRolePolicy.Grants["Courier Consulta"]);
        Assert.IsFalse(CourierRolePolicy.Grants["Courier Operativo"].Contains("courier.miami-locker.notify"));
        Assert.IsFalse(CourierRolePolicy.Grants["Courier Operativo"].Contains("courier.miami-locker.delete"));
        Assert.IsTrue(CourierRolePolicy.Grants["Courier Supervisor"].Contains("courier.miami-locker.delete"));
    }
}
