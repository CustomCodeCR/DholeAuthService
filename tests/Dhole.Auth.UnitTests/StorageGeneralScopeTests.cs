using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;
[TestClass]
public sealed class StorageGeneralScopeTests
{
    [TestMethod]
    [DataRow("storage.files.create", "dhole.storage.files.create")]
    [DataRow("storage.files.create", "dhole.storage.marketing-files.create")]
    [DataRow("storage.files.download", "dhole.storage.files.download")]
    public void ScopeHasOnlyExpectedGrantSource(string source, string code)
    {
        var assembly = typeof(DatabaseSeeder).Assembly;
        var migration = assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants")!.GetValue(null)!;
        var catalog = assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        Assert.AreEqual(1, definitions.Cast<object>().Count(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)! == code));
        CollectionAssert.AreEqual(new[] { source }, grants.Where(g => g.Value.Contains(code)).Select(g => g.Key).ToArray());
    }
}
