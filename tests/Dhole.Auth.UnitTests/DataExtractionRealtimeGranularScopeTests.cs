using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class DataExtractionRealtimeGranularScopeTests
{
    [TestMethod]
    public void RecoveryGrantsAreIndependentAndOnlyFromExistingExtractionView()
    {
        var assembly = typeof(DatabaseSeeder).Assembly;
        var migration = assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants")!.GetValue(null)!;
        var catalog = assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var codes = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).ToArray();
        foreach (var scope in new[] { "dhole.data-extraction.realtime-access.execution.view", "dhole.data-extraction.realtime-access.emailjob.view", "dhole.data-extraction.realtime-access.airequest.view" })
        {
            Assert.AreEqual(1, codes.Count(x => x == scope), scope);
            CollectionAssert.AreEquivalent(new[] { "data-extraction.email-extractions.view" }, grants.Where(x => x.Value.Contains(scope)).Select(x => x.Key).ToArray(), scope);
        }
    }
}
