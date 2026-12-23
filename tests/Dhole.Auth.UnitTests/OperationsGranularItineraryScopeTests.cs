using System.Reflection;
using System.Collections;
using Dhole.Auth.Persistence.Seed;
namespace Dhole.Auth.UnitTests;
[TestClass]
public sealed class OperationsGranularItineraryScopeTests
{
    [TestMethod]
    public void Endpoint_grants_preserve_legacy_and_team_boundaries()
    {
        var assembly = typeof(DatabaseSeeder).Assembly;
        var migration = assembly.GetType("Dhole.Auth.Persistence.Seed.GranularScopeGrantMigration", true)!;
        var grants = (IReadOnlyDictionary<string, string[]>)migration.GetProperty("ExistingGrants")!.GetValue(null)!;
        var catalog = assembly.GetType("Dhole.Auth.Persistence.Seed.AuthScopeCatalog", true)!;
        var definitions = (IEnumerable)catalog.GetProperty("Scopes", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        var codes = definitions.Cast<object>().Select(x => (string)x.GetType().GetProperty("Code")!.GetValue(x)!).ToArray();
        string[] expected = ["dhole.operations.transit.view-tracking", "dhole.operations.transit.create-observation", "dhole.operations.transit.review-origin", "dhole.operations.transit.confirm-arrival", "dhole.operations.transit.handoff", "dhole.operations.itinerary.view", "dhole.operations.itinerary.save-draft", "dhole.operations.itinerary.edit-estimates", "dhole.operations.consolidation-itineraries.view", "dhole.operations.consolidation-itineraries.create", "dhole.operations.consolidation-itineraries.edit", "dhole.operations.consolidation-itineraries.link-case", "dhole.operations.consolidation-itineraries.view-cases", "dhole.operations.origin.transfer", "dhole.operations.workflow.prepare", "dhole.operations.itinerary.confirm-actuals", "dhole.operations.itinerary.save-destination-draft", "dhole.operations.itinerary.complete-destination", "dhole.operations.workflow.complete-documentation"];
        var field = typeof(OperationsTeamScopePolicy).GetField("ConfigEndpointGrants", BindingFlags.NonPublic | BindingFlags.Static)!;
        var team = ((string Source, string Target)[])field.GetValue(null)!;
        Assert.IsFalse(grants["operations.consolidation-itinerary.read"].Any(code => code.StartsWith("dhole.pricing.")));
        Assert.IsFalse(grants["operations.consolidation-itinerary.manage"].Any(code => code.StartsWith("dhole.pricing.")));
        foreach (var code in expected) Assert.AreEqual(1, codes.Count(c => c == code));
        CollectionAssert.AreEquivalent(new[] { "dhole.operations.transit.view-tracking" }, grants["operations.origin.read"].Where(expected.Contains).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.operations.transit.view-tracking" }, team.Where(x => x.Source == "operations.origin.read" && expected.Contains(x.Target)).Select(x => x.Target).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.operations.transit.view-tracking" }, grants["operations.transit.read"].Where(expected.Contains).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.operations.transit.view-tracking" }, team.Where(x => x.Source == "operations.transit.read" && expected.Contains(x.Target)).Select(x => x.Target).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.operations.transit.view-tracking" }, grants["operations.transit.manage"].Where(expected.Contains).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.operations.transit.view-tracking" }, team.Where(x => x.Source == "operations.transit.manage" && expected.Contains(x.Target)).Select(x => x.Target).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.operations.transit.create-observation", "dhole.operations.transit.confirm-arrival" }, grants["operations.origin.update"].Where(expected.Contains).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.operations.transit.create-observation", "dhole.operations.transit.confirm-arrival" }, team.Where(x => x.Source == "operations.origin.update" && expected.Contains(x.Target)).Select(x => x.Target).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.operations.transit.create-observation", "dhole.operations.transit.review-origin", "dhole.operations.transit.confirm-arrival", "dhole.operations.transit.handoff", "dhole.operations.itinerary.edit-estimates", "dhole.operations.itinerary.confirm-actuals" }, grants["operations.transit.update"].Where(expected.Contains).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.operations.transit.create-observation", "dhole.operations.transit.review-origin", "dhole.operations.transit.confirm-arrival", "dhole.operations.transit.handoff", "dhole.operations.itinerary.edit-estimates", "dhole.operations.itinerary.confirm-actuals" }, team.Where(x => x.Source == "operations.transit.update" && expected.Contains(x.Target)).Select(x => x.Target).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.operations.itinerary.view" }, grants["operations.case.read"].Where(expected.Contains).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.operations.itinerary.view" }, team.Where(x => x.Source == "operations.case.read" && expected.Contains(x.Target)).Select(x => x.Target).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.operations.itinerary.save-draft", "dhole.operations.workflow.prepare" }, grants["operations.itinerary.configure"].Where(expected.Contains).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.operations.itinerary.save-draft", "dhole.operations.workflow.prepare" }, team.Where(x => x.Source == "operations.itinerary.configure" && expected.Contains(x.Target)).Select(x => x.Target).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.operations.consolidation-itineraries.view", "dhole.operations.consolidation-itineraries.view-cases" }, grants["operations.consolidation-itinerary.read"].Where(expected.Contains).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.operations.consolidation-itineraries.view", "dhole.operations.consolidation-itineraries.view-cases" }, team.Where(x => x.Source == "operations.consolidation-itinerary.read" && expected.Contains(x.Target)).Select(x => x.Target).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.operations.consolidation-itineraries.create", "dhole.operations.consolidation-itineraries.edit", "dhole.operations.consolidation-itineraries.link-case" }, grants["operations.consolidation-itinerary.manage"].Where(expected.Contains).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.operations.consolidation-itineraries.create", "dhole.operations.consolidation-itineraries.edit", "dhole.operations.consolidation-itineraries.link-case" }, team.Where(x => x.Source == "operations.consolidation-itinerary.manage" && expected.Contains(x.Target)).Select(x => x.Target).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.operations.origin.transfer" }, grants["operations.workflow.transfer"].Where(expected.Contains).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.operations.origin.transfer" }, team.Where(x => x.Source == "operations.workflow.transfer" && expected.Contains(x.Target)).Select(x => x.Target).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.operations.itinerary.save-destination-draft", "dhole.operations.itinerary.complete-destination" }, grants["operations.destination.update"].Where(expected.Contains).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.operations.itinerary.save-destination-draft", "dhole.operations.itinerary.complete-destination" }, team.Where(x => x.Source == "operations.destination.update" && expected.Contains(x.Target)).Select(x => x.Target).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.operations.workflow.complete-documentation" }, grants["operations.document.manage"].Where(expected.Contains).ToArray());
        CollectionAssert.AreEquivalent(new[] { "dhole.operations.workflow.complete-documentation" }, team.Where(x => x.Source == "operations.document.manage" && expected.Contains(x.Target)).Select(x => x.Target).ToArray());
        var user = Guid.NewGuid();
        var eligible = new HashSet<Guid> { user };
        var transit = OperationsTeamScopePolicy.Resolve([new OperationsTeamScopePolicy.Membership(user, "TRANSITO", false)], eligible);
        var origin = OperationsTeamScopePolicy.Resolve([new OperationsTeamScopePolicy.Membership(user, "COORDINACION_ORIGEN", false)], eligible);
        Assert.IsTrue(transit.Contains(new(user, "dhole.operations.transit.handoff")));
        Assert.IsTrue(origin.Contains(new(user, "dhole.operations.transit.create-observation")));
        Assert.IsFalse(origin.Contains(new(user, "dhole.operations.transit.handoff")));
        Assert.IsFalse(transit.Contains(new(user, "dhole.operations.itinerary.complete-destination")));
        var panama = OperationsTeamScopePolicy.Resolve([new OperationsTeamScopePolicy.Membership(user, "PANAMA", false)], eligible);
        var costaRica = OperationsTeamScopePolicy.Resolve([new OperationsTeamScopePolicy.Membership(user, "COSTA_RICA", false)], eligible);
        foreach (var code in new[] { "dhole.operations.transit.view-tracking", "dhole.operations.transit.create-observation", "dhole.operations.itinerary.edit-estimates", "dhole.operations.itinerary.confirm-actuals" })
        {
            Assert.IsTrue(panama.Contains(new(user, code)));
            Assert.AreEqual(code == "dhole.operations.itinerary.edit-estimates", costaRica.Contains(new(user, code)));
            CollectionAssert.Contains(grants["operations.panama.manage"], code);
        }
        Assert.IsFalse(panama.Contains(new(user, "operations.transit.update")));
        Assert.IsFalse(panama.Contains(new(user, "dhole.operations.transit.handoff")));
        Assert.IsFalse(panama.Contains(new(user, "dhole.operations.transit.review-origin")));
        Assert.IsEmpty(OperationsTeamScopePolicy.Resolve([], eligible));
    }
}
