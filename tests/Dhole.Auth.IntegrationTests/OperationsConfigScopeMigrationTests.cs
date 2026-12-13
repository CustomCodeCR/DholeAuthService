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
public sealed class OperationsConfigScopeMigrationTests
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
    public async Task ConfigGrantsMigrateInSeparateSourcesAndReseedDoesNotRestoreRevokedGrants()
    {
        var cs = Environment.GetEnvironmentVariable("AUTH_IDENTITY_TEST_POSTGRES");
        if (string.IsNullOrWhiteSpace(cs)) Assert.Inconclusive("Requires isolated PostgreSQL CI database.");
        var connection = new NpgsqlConnectionStringBuilder(cs!) { Database = "auth_ops_cfg_" + Guid.NewGuid().ToString("N"), Pooling = false };
        var options = new DbContextOptionsBuilder<ServiceDbContext>().UseNpgsql(connection.ConnectionString, x => x.EnableRetryOnFailure()).Options;
        var cache = new RecordingCache();
        var mappings = new[] {
            ("operations.destination.read", "dhole.config.operations.destination-profiles.resolve"),
            ("operations.itinerary.configure", "dhole.config.operations.route-locations.resolve"),
            ("operations.origin.read", "dhole.config.operations.transition-rules.view"),
            ("operations.audit.read", "dhole.auth.operations-audit-actors.view")
        };
        var rows = new List<(Guid Role, Guid User, Guid TeamUser, string Source, string Target)>();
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
                for (var i = 0; i < mappings.Length; i++)
                {
                    var (source, target) = mappings[i];
                    var scope = Scope.Create(source, source, null);
                    var role = Role.Create("Config action " + i, null);
                    role.AssignScope(scope.Id);
                    var user = User.Create("ops-config-" + i, $"ops-config-{i}@example.test", "Operations test", UserType.Internal, "unused-test-hash", null);
                    user.AssignScope(scope.Id);
                    user.AssignRole(role.Id);
                    db.Scopes.Add(scope);
                    db.Roles.Add(role);
                    db.Users.Add(user);
                    rows.Add((role.Id, user.Id, Guid.NewGuid(), source, target));
                }
                await db.SaveChangesAsync();
                foreach (var row in rows)
                    await db.Database.ExecuteSqlInterpolatedAsync($"""
                        INSERT INTO auth."OperationsTeamScopeGrants" ("UserId", "ScopeCode") VALUES ({row.TeamUser}, {row.Source})
                        """);
            }
            await using (var db = new ServiceDbContext(options)) await Seed(db, cache);
            await using (var db = new ServiceDbContext(options))
            {
                foreach (var row in rows)
                {
                    var role = await (from g in db.RoleScopes join s in db.Scopes on g.ScopeId equals s.Id where g.RoleId == row.Role && s.Code == row.Target select s.Code).ToArrayAsync();
                    var direct = await (from g in db.UserScopes join s in db.Scopes on g.ScopeId equals s.Id where g.UserId == row.User && s.Code == row.Target select s.Code).ToArrayAsync();
                    var team = await db.Database.SqlQuery<string>($"""
                        SELECT "ScopeCode" AS "Value" FROM auth."OperationsTeamScopeGrants" WHERE "UserId" = {row.TeamUser} AND "ScopeCode" = {row.Target}
                        """).ToListAsync();
                    CollectionAssert.AreEquivalent(new[] { row.Target }, role);
                    CollectionAssert.AreEquivalent(new[] { row.Target }, direct);
                    CollectionAssert.AreEquivalent(new[] { row.Target }, team);
                    Assert.IsFalse(await db.UserScopes.AnyAsync(g => g.UserId == row.TeamUser));
                    Assert.IsTrue(cache.Removed.Contains(row.TeamUser));
                    var target = await db.Scopes.SingleAsync(s => s.Code == row.Target);
                    await db.UserScopes.Where(g => g.UserId == row.User && g.ScopeId == target.Id).ExecuteDeleteAsync();
                    await db.RoleScopes.Where(g => g.RoleId == row.Role && g.ScopeId == target.Id).ExecuteDeleteAsync();
                    await db.Database.ExecuteSqlInterpolatedAsync($"""
                        DELETE FROM auth."OperationsTeamScopeGrants" WHERE "UserId" = {row.TeamUser} AND "ScopeCode" = {row.Target}
                        """);
                }
            }
            await using (var db = new ServiceDbContext(options)) await Seed(db, cache);
            await using (var db = new ServiceDbContext(options))
            {
                foreach (var row in rows)
                {
                    var target = await db.Scopes.SingleAsync(s => s.Code == row.Target);
                    Assert.IsFalse(await db.UserScopes.AnyAsync(g => g.UserId == row.User && g.ScopeId == target.Id));
                    Assert.IsFalse(await db.RoleScopes.AnyAsync(g => g.RoleId == row.Role && g.ScopeId == target.Id));
                    var remaining = await db.Database.SqlQuery<string>($"""
                        SELECT "ScopeCode" AS "Value" FROM auth."OperationsTeamScopeGrants" WHERE "UserId" = {row.TeamUser} AND "ScopeCode" = {row.Target}
                        """).ToListAsync();
                    Assert.IsEmpty(remaining);
                }
            }
        }
        finally
        {
            await using var db = new ServiceDbContext(options);
            await db.Database.EnsureDeletedAsync();
        }
    }
}
