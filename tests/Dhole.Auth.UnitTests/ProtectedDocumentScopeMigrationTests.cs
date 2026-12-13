using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class ProtectedDocumentScopeMigrationTests
{
    [TestMethod]
    public void CatalogAndGrantMappingPreserveReadOnlyFinancialException()
    {
        var assembly = typeof(DatabaseSeeder).Assembly;
        var catalog = assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var codes = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).ToArray();
        var expected = new[] { "dhole.storage.operations-documents.create", "dhole.storage.operations-documents.view-registration", "dhole.storage.operations-documents.download", "dhole.operations.document-access.check-upload", "dhole.operations.document-access.check-read" };
        var migration = assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants")!.GetValue(null)!;
        foreach (var scope in expected) Assert.AreEqual(1, codes.Count(x => x == scope), scope);
        CollectionAssert.AreEquivalent(expected, grants["operations.case.read"].Where(expected.Contains).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.storage.operations-documents.download", "dhole.operations.document-access.check-read" }, grants["operations.closure.financial.approve"].Where(expected.Contains).ToArray());
    }
}
