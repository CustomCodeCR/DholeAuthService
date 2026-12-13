using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class DataExtractionGranularEmailDocumentScopeTests
{
    [TestMethod]
    public void EmailAndDocumentScopesAreUniqueAndExplicit()
    {
        var assembly = typeof(DatabaseSeeder).Assembly;
        var migration = assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants")!.GetValue(null)!;
        var catalog = assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var codes = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).ToArray();
        var baseline = (string[])assembly.GetType("Dhole.Auth.Persistence.Seed.NotificationInboxInitialGrants", true)!.GetField("Codes")!.GetValue(null)!;
        foreach (var scope in new[]
        {
            "dhole.data-extraction.email-accounts.view",
            "dhole.data-extraction.email-accounts.create",
            "dhole.data-extraction.email-accounts.edit",
            "dhole.data-extraction.email-accounts.set-active",
            "dhole.data-extraction.email-accounts.delete",
            "dhole.data-extraction.email-messages.view",
            "dhole.data-extraction.pricing-imports.view-email-source",
            "dhole.data-extraction.email-messages.view-detail",
            "dhole.data-extraction.email-messages.ignore",
            "dhole.data-extraction.email-messages.reprocess",
            "dhole.data-extraction.email-extractions.send-to-pricing",
            "dhole.data-extraction.email-extractions.view",
            "dhole.data-extraction.tabular.extract",
            "dhole.data-extraction.documents.analyze",
        })
        {
            Assert.AreEqual(1, codes.Count(x => x == scope), scope);
            Assert.IsFalse(grants.Values.Any(x => x.Contains(scope)), scope);
            Assert.IsFalse(baseline.Contains(scope), scope);
        }
    }
}
