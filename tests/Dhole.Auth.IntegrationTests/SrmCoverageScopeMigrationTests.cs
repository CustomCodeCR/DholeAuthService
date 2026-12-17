using System.Reflection;
using Dhole.Auth.Application.Abstractions.Permissions;
using Dhole.Auth.Domain.Roles.Entities;
using Dhole.Auth.Domain.Scopes.Entities;
using Dhole.Auth.Domain.Users.Entities;
using Dhole.Auth.Domain.Users.Enums;
using Dhole.Auth.Persistence.DbContexts;
using Dhole.Auth.Persistence.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Npgsql;

namespace Dhole.Auth.IntegrationTests;

[TestClass]
public sealed class SrmCoverageScopeMigrationTests
{
    private sealed class RecordingCache : IEffectivePermissionCache
    {
        public HashSet<Guid> Removed { get; } = [];
        public Task<EffectivePermissions?> GetAsync(Guid userId, CancellationToken cancellationToken = default) => Task.FromResult<EffectivePermissions?>(null);
        public Task SetAsync(EffectivePermissions permissions, TimeSpan expiration, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task RemoveAsync(Guid userId, CancellationToken cancellationToken = default) { Removed.Add(userId); return Task.CompletedTask; }
    }
    private static Task Seed(ServiceDbContext db, RecordingCache cache) =>
        (Task)typeof(DatabaseSeeder).GetMethod("SeedScopesAsync", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(new DatabaseSeeder(db, null!, cache, Options.Create(new SuperAdminSeedOptions())), [CancellationToken.None])!;

    [TestMethod]
    public async Task CoverageMigrationPreservesRoleDirectAndTeamGrantBoundaries()
    {
        var cs = Environment.GetEnvironmentVariable("AUTH_IDENTITY_TEST_POSTGRES");
        if (string.IsNullOrWhiteSpace(cs)) Assert.Inconclusive("Requires isolated PostgreSQL CI database.");
        var connection = new NpgsqlConnectionStringBuilder(cs!) { Database = "auth_srm_coverage_" + Guid.NewGuid().ToString("N"), Pooling = false };
        var options = new DbContextOptionsBuilder<ServiceDbContext>().UseNpgsql(connection.ConnectionString, x => x.EnableRetryOnFailure()).Options;
        var cache = new RecordingCache();
        var team = Guid.NewGuid();
        var unrelated = Guid.NewGuid();
        Guid pricingRole, originUser;
        const string road = "dhole.config.srm.operations-road-supplier-coverage.view";
        const string payee = "dhole.config.srm.pricing-suppliers.view";
        const string coverage = "dhole.config.srm.pricing-supplier-coverage.view";
        try
        {
            await using (var db = new ServiceDbContext(options))
            {
                await db.Database.EnsureCreatedAsync();
                await db.Database.ExecuteSqlRawAsync("""
                    CREATE TABLE auth."OperationsTeamScopeGrants" (
                        "UserId" uuid NOT NULL, "ScopeCode" varchar(150) NOT NULL,
                        PRIMARY KEY ("UserId", "ScopeCode"));
                    """);
                var pricing = Scope.Create("pricing.cost.view", "Pricing cost", null);
                var origin = Scope.Create("operations.origin.read", "Origin", null);
                var role = Role.Create("Coverage custom pricing", null);
                role.AssignScope(pricing.Id);
                var user = User.Create("coverage-origin", "coverage-origin@example.test", "Origin test", UserType.Internal, "unused-test-hash", null);
                user.AssignScope(origin.Id);
                db.Scopes.AddRange(pricing, origin);
                db.Roles.Add(role);
                db.Users.Add(user);
                await db.SaveChangesAsync();
                pricingRole = role.Id; originUser = user.Id;
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    INSERT INTO auth."OperationsTeamScopeGrants" ("UserId", "ScopeCode")
                    VALUES ({team}, 'operations.origin.read'), ({unrelated}, 'operations.case.read')
                    """);
            }
            await using (var db = new ServiceDbContext(options)) await Seed(db, cache);
            await using (var db = new ServiceDbContext(options))
            {
                var role = await (from g in db.RoleScopes join s in db.Scopes on g.ScopeId equals s.Id where g.RoleId == pricingRole && s.Code.StartsWith("dhole.config.srm.") select s.Code).ToArrayAsync();
                CollectionAssert.AreEquivalent(new[] { payee, coverage }, role);
                var direct = await (from g in db.UserScopes join s in db.Scopes on g.ScopeId equals s.Id where g.UserId == originUser && s.Code.StartsWith("dhole.config.srm.") select s.Code).ToArrayAsync();
                CollectionAssert.AreEquivalent(new[] { road }, direct);
                var stored = await db.Database.SqlQuery<string>($"""
                    SELECT "ScopeCode" AS "Value" FROM auth."OperationsTeamScopeGrants" WHERE "UserId" = {team}
                    """).ToListAsync();
                CollectionAssert.AreEquivalent(new[] { "operations.origin.read", road, "dhole.config.operations.transition-rules.view", "dhole.operations.origin.view-profile", "dhole.operations.origin.view-transition-checklist", "dhole.operations.transit.view-tracking" }, stored);
                var other = await db.Database.SqlQuery<string>($"""
                    SELECT "ScopeCode" AS "Value" FROM auth."OperationsTeamScopeGrants" WHERE "UserId" = {unrelated}
                    """).ToListAsync();
                CollectionAssert.AreEquivalent(new[] { "operations.case.read", "dhole.operations.cases.view-contacts", "dhole.operations.cases.view-detail", "dhole.operations.cases.view-extraction-jobs", "dhole.operations.dashboard.view", "dhole.operations.cases.view-tabs", "dhole.operations.cases.view-tabs-v2", "dhole.operations.cases.view-workspace", "dhole.operations.apertures.view-completeness", "dhole.operations.apertures.view-draft", "dhole.operations.collaboration.view", "dhole.operations.collaboration.edit-customer-status", "dhole.operations.collaboration.create-note", "dhole.operations.collaboration.create-attachment", "dhole.operations.collaboration.create-instruction", "dhole.operations.collaboration.create-followup", "dhole.operations.collaboration.create-task", "dhole.operations.collaboration.edit-task", "dhole.operations.collaboration.delete-task", "dhole.operations.collaboration.complete-task", "dhole.operations.documents.view", "dhole.operations.road-documents.view-reference", "dhole.operations.road-documents.view-draft", "dhole.operations.road-documents.view-preview", "dhole.operations.customer-notifications.view", "dhole.operations.customer-notifications.send", "dhole.operations.itinerary.view", "dhole.storage.operations-documents.create", "dhole.storage.operations-documents.view-registration", "dhole.storage.operations-documents.download", "dhole.operations.document-access.check-upload", "dhole.operations.document-access.check-read" }, other);
                Assert.IsTrue(cache.Removed.Contains(team));
                Assert.IsTrue(cache.Removed.Contains(originUser));
                Assert.IsFalse(await db.UserScopes.AnyAsync(g => g.UserId == team));
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    DELETE FROM auth."OperationsTeamScopeGrants" WHERE "UserId" = {team} AND "ScopeCode" = {road}
                    """);
            }
            await using (var db = new ServiceDbContext(options)) await Seed(db, cache);
            await using (var db = new ServiceDbContext(options))
            {
                var stored = await db.Database.SqlQuery<string>($"""
                    SELECT "ScopeCode" AS "Value" FROM auth."OperationsTeamScopeGrants" WHERE "UserId" = {team}
                    """).ToListAsync();
                CollectionAssert.AreEquivalent(new[] { "operations.origin.read", "dhole.config.operations.transition-rules.view", "dhole.operations.origin.view-profile", "dhole.operations.origin.view-transition-checklist", "dhole.operations.transit.view-tracking" }, stored);
            }
        }
        finally
        {
            await using var db = new ServiceDbContext(options);
            await db.Database.EnsureDeletedAsync();
        }
    }
}
