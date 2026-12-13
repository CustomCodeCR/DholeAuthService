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
        CollectionAssert.AreEquivalent(new[] { "dhole.gateway.operations.realtime-ticket.create" }, grants["operations.case.read"]);
        CollectionAssert.AreEquivalent(new[] { "dhole.gateway.operations.realtime-events.view" }, grants["operations.realtime.read"]);
    }
}
