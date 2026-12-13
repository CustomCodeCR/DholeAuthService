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
        CollectionAssert.AreEquivalent(new[] { "dhole.gateway.operations.realtime-ticket.create", "dhole.operations.cases.view-contacts", "dhole.operations.cases.view-detail", "dhole.operations.cases.view-extraction-jobs", "dhole.operations.dashboard.view", "dhole.operations.cases.view-tabs", "dhole.operations.cases.view-tabs-v2", "dhole.operations.cases.view-workspace", "dhole.operations.apertures.view-completeness", "dhole.operations.apertures.view-draft" }, grants["operations.case.read"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.gateway.operations.realtime-events.view" }, grants["operations.realtime.read"]);
    }
}
