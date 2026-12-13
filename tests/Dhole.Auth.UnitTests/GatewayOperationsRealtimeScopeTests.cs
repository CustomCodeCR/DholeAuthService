using System.Reflection;
using Dhole.Auth.Persistence.Seed;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.UnitTests;

[TestClass]
public sealed class GatewayOperationsRealtimeScopeTests
{
    [TestMethod]
    public void TicketAndRecoveryMigrateFromSeparateLegacyGrants()
    {
        var type = typeof(DatabaseSeeder).Assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)type.GetProperty("ExistingGrants", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        CollectionAssert.AreEquivalent(new[] { "dhole.gateway.operations.realtime-ticket.create", "dhole.operations.cases.view-contacts", "dhole.operations.cases.view-detail", "dhole.operations.cases.view-extraction-jobs", "dhole.operations.dashboard.view", "dhole.operations.cases.view-tabs", "dhole.operations.cases.view-tabs-v2", "dhole.operations.cases.view-workspace", "dhole.operations.apertures.view-completeness", "dhole.operations.apertures.view-draft", "dhole.operations.collaboration.view", "dhole.operations.collaboration.create-note", "dhole.operations.collaboration.create-attachment", "dhole.operations.collaboration.create-instruction", "dhole.operations.collaboration.create-followup", "dhole.operations.collaboration.create-task", "dhole.operations.collaboration.edit-task", "dhole.operations.collaboration.delete-task", "dhole.operations.collaboration.complete-task", "dhole.operations.documents.view", "dhole.operations.road-documents.view-reference", "dhole.operations.road-documents.view-draft", "dhole.operations.road-documents.view-preview", "dhole.operations.customer-notifications.view", "dhole.operations.customer-notifications.send", "dhole.operations.itinerary.view", "dhole.storage.operations-documents.create", "dhole.storage.operations-documents.view-registration", "dhole.storage.operations-documents.download", "dhole.operations.document-access.check-upload", "dhole.operations.document-access.check-read" }, grants["operations.case.read"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.gateway.operations.realtime-events.view" }, grants["operations.realtime.read"]);
    }
}
