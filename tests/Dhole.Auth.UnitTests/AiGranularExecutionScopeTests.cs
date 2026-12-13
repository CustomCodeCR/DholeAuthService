using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections;
using System.Reflection;
using Dhole.Auth.Persistence.Seed;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class AiGranularExecutionScopeTests
{
    [TestMethod]
    public void EveryCapabilityHasExactlyOneLegacySource()
    {
        var assembly = typeof(DatabaseSeeder).Assembly;
        var migration = assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants")!.GetValue(null)!;
        var catalog = assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var codes = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).ToArray();
        var expected = new (string Legacy, string Scope)[] {
            ("ai.execution.view", "dhole.ai.executions.view"),
            ("ai.execution.view", "dhole.ai.executions.view-detail"),
            ("ai.execution.view", "dhole.ai.operations.view-state"),
            ("ai.execution.view", "dhole.ai.jobs.search"),
            ("ai.execution.execute", "dhole.ai.executions.chat"),
            ("ai.execution.execute", "dhole.ai.executions.structured"),
            ("ai.execution.execute", "dhole.ai.executions.embeddings"),
            ("ai.execution.execute", "dhole.ai.executions.chat-file"),
            ("ai.execution.cancel", "dhole.ai.executions.cancel"),
            ("ai.execution.cancel", "dhole.ai.jobs.cancel"),
            ("ai.execution.cancel", "dhole.ai.jobs.retry"),
            ("ai.execution.cancel", "dhole.ai.redis.clear-pending"),
            ("ai.execution.cancel", "dhole.ai.redis.trim"),
            ("ai.execution.cancel", "dhole.ai.mongo.purge-execution-snapshots"),
            ("ai.execution.cancel", "dhole.ai.ollama.unload-model"),
            ("pricing.workspace.access", "dhole.ai.logistics.nearest-ports"),
            ("pricing.workspace.access", "dhole.ai.logistics.analyze-news"),
        };
        foreach (var (legacy, scope) in expected)
        {
            Assert.AreEqual(1, codes.Count(x => x == scope), scope);
            CollectionAssert.AreEquivalent(new[] { legacy }, grants.Where(x => x.Value.Contains(scope)).Select(x => x.Key).ToArray(), scope);
        }
    }
}
