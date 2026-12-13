using System.Reflection;
using Dhole.Auth.Application.Abstractions.Permissions;
using Dhole.Auth.Domain.Roles.Entities;
using Dhole.Auth.Domain.Scopes.Entities;
using Dhole.Auth.Persistence.DbContexts;
using Dhole.Auth.Persistence.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Npgsql;

namespace Dhole.Auth.IntegrationTests;

[TestClass]
public sealed class PricingDashboardGrantMigrationTests
{
    private sealed class Cache : IEffectivePermissionCache
    {
        public Task<EffectivePermissions?> GetAsync(Guid userId, CancellationToken cancellationToken = default) => Task.FromResult<EffectivePermissions?>(null);
        public Task SetAsync(EffectivePermissions permissions, TimeSpan expiration, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task RemoveAsync(Guid userId, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }
    private static Task Seed(ServiceDbContext db) =>
        (Task)typeof(DatabaseSeeder).GetMethod("SeedScopesAsync", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(new DatabaseSeeder(db, null!, new Cache(), Options.Create(new SuperAdminSeedOptions())), [CancellationToken.None])!;

    [TestMethod]
    public async Task DashboardRoleAliasesAndLegacyGrantsAreMigratedOnce()
    {
        var cs = Environment.GetEnvironmentVariable("AUTH_IDENTITY_TEST_POSTGRES");
        if (string.IsNullOrWhiteSpace(cs)) Assert.Inconclusive("Requires isolated PostgreSQL CI database.");
        var connection = new NpgsqlConnectionStringBuilder(cs!) { Database = "auth_pricing_dash_" + Guid.NewGuid().ToString("N"), Pooling = false };
        var options = new DbContextOptionsBuilder<ServiceDbContext>().UseNpgsql(connection.ConnectionString, x => x.EnableRetryOnFailure()).Options;
        Guid aliasId, aliasOnlyId, legacyId, otherId;
        try
        {
            await using (var db = new ServiceDbContext(options))
            {
                await db.Database.EnsureCreatedAsync();
                var legacy = Scope.Create("pricing.rate-request.view-all", "Legacy dashboard access", null);
                var alias = Role.Create("SuperUsuario", null);
                alias.AssignScope(legacy.Id);
                var aliasOnly = Role.Create("SuperUser", null);
                var legacyRole = Role.Create("Commercial dashboard reader", null);
                legacyRole.AssignScope(legacy.Id);
                var other = Role.Create("Ordinary dashboard test role", null);
                db.Scopes.Add(legacy);
                db.Roles.AddRange(alias, aliasOnly, legacyRole, other);
                await db.SaveChangesAsync();
                aliasId = alias.Id; aliasOnlyId = aliasOnly.Id; legacyId = legacyRole.Id; otherId = other.Id;
            }
            await using (var db = new ServiceDbContext(options)) await Seed(db);
            var expected = new[] { "dhole.pricing.seller-rates.view-dashboard", "dhole.pricing.rate-requests.view-dashboard" };
            await using (var db = new ServiceDbContext(options))
            {
                var grants = db.RoleScopes.Join(db.Scopes, g => g.ScopeId, s => s.Id, (g,s) => new { g.RoleId, s.Code });
                foreach (var roleId in new[] { aliasId, aliasOnlyId, legacyId })
                    CollectionAssert.AreEquivalent(expected, await grants.Where(g => g.RoleId == roleId && expected.Contains(g.Code)).Select(g => g.Code).ToArrayAsync());
                Assert.IsFalse(await grants.AnyAsync(g => g.RoleId == otherId && expected.Contains(g.Code)));
                var target = await db.Scopes.SingleAsync(x => x.Code == expected[0]);
                await db.RoleScopes.Where(g => g.RoleId == aliasId && g.ScopeId == target.Id).ExecuteDeleteAsync();
            }
            await using (var db = new ServiceDbContext(options)) await Seed(db);
            await using (var db = new ServiceDbContext(options))
            {
                var target = await db.Scopes.SingleAsync(x => x.Code == expected[0]);
                Assert.IsFalse(await db.RoleScopes.AnyAsync(g => g.RoleId == aliasId && g.ScopeId == target.Id));
            }
        }
        finally
        {
            await using var db = new ServiceDbContext(options);
            await db.Database.EnsureDeletedAsync();
        }
    }
}
