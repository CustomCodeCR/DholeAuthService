using System.Reflection;
using System.Collections;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class GranularScopeCatalogTests
{
    [TestMethod]
    public void AddedScopesAreUniqueAndMigrationSourcesRemainRegistered()
    {
        var assembly = typeof(DatabaseSeeder).Assembly;
        var catalog = assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var codes = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).ToArray();
        var expected = new[] { "dhole.notifications.templates.view", "dhole.notifications.templates.view-detail", "dhole.notifications.templates.create", "dhole.notifications.templates.edit", "dhole.notifications.templates.set-active", "dhole.notifications.templates.delete", "dhole.data-extraction.queue.view-overview", "dhole.data-extraction.queue-jobs.view", "dhole.data-extraction.queue-jobs.retry" };
        foreach (var report in new[] { "dhole.reports.templates.view", "dhole.reports.templates.view-by-code", "dhole.reports.templates.view-detail", "dhole.reports.templates.download-preview", "dhole.reports.templates.render-preview", "dhole.reports.templates.create", "dhole.reports.templates.edit", "dhole.reports.templates.delete", "dhole.reports.reports.generate", "dhole.reports.reports.generate-by-code" })
            Assert.AreEqual(1, codes.Count(x => x == report), report);
        foreach (var signature in new[] { "dhole.content.signatures.view", "dhole.content.signatures.view-detail", "dhole.content.signatures.subscribe", "dhole.content.signatures.create", "dhole.content.signatures.edit", "dhole.content.signatures.delete" })
            Assert.AreEqual(1, codes.Count(x => x == signature), signature);
        Assert.IsFalse(codes.Any(x => x.StartsWith("cms.")));
        foreach (var audit in new[] { "dhole.auditlogs.events.view", "dhole.auditlogs.events.view-summary", "dhole.auditlogs.events.view-detail", "dhole.auditlogs.entity-history.view", "dhole.auditlogs.user-history.view", "dhole.auditlogs.correlation-history.view", "dhole.auditlogs.pricing-rate-history.view" })
            Assert.AreEqual(1, codes.Count(x => x == audit), audit);
        foreach (var code in expected) Assert.AreEqual(1, codes.Count(x => x == code), code);
        foreach (var old in new[] { "notifications.messages.view", "notifications.templates.manage", "ai.execution.view", "ai.execution.cancel" })
            Assert.IsTrue(codes.Contains(old), old);
    }
}
