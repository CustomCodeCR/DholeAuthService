using System.Collections;
using Dhole.Auth.Persistence.Seed;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class SignaturePermissionCatalogTests
{
    [TestMethod]
    public void CatalogContainsSixGranularSignatureScopesAndFourTemporaryMigrationSourcesButNoCmsScopes()
    {
        var type = typeof(DatabaseSeeder).Assembly.GetType("Dhole.Auth.Persistence.Seed.ContentScopes")!;
        var values = (IEnumerable)type.GetProperty("All")!.GetValue(null)!;
        var codes = values.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).ToArray();
        CollectionAssert.AreEquivalent(new[] { "content.signatures.view", "content.signatures.create", "content.signatures.edit", "content.signatures.delete",
            "dhole.content.signatures.view", "dhole.content.signatures.view-detail", "dhole.content.signatures.subscribe",
            "dhole.content.signatures.create", "dhole.content.signatures.edit", "dhole.content.signatures.delete" }, codes);
        var catalog = typeof(DatabaseSeeder).Assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog")!;
        var all = (IEnumerable)catalog.GetProperty("Scopes")!.GetValue(null)!;
        Assert.IsFalse(all.Cast<object>().Any(x => ((string)x.GetType().GetProperty("Code")!.GetValue(x)!).StartsWith("cms.", StringComparison.Ordinal)));
        var mapping = (IReadOnlyDictionary<string,string>)type.GetProperty("RetiredSignatureGrants")!.GetValue(null)!;
        Assert.AreEqual(4, mapping.Count);
        foreach (var operation in new[] { "view", "create", "edit", "delete" })
            Assert.AreEqual("content.signatures." + operation, mapping["cms." + operation]);
    }
}
