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
public sealed class DatabaseMaintenanceScopeMigrationTests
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
    public async Task MaintenanceGrantsMigrateOnceWithoutExpandingOtherRoles()
    {
        var cs = Environment.GetEnvironmentVariable("AUTH_IDENTITY_TEST_POSTGRES");
        if (string.IsNullOrWhiteSpace(cs)) Assert.Inconclusive("Requires isolated PostgreSQL CI database.");
        var connection = new NpgsqlConnectionStringBuilder(cs!) { Database = "auth_maintenance_scope_test_" + Guid.NewGuid().ToString("N"), Pooling = false };
        var options = new DbContextOptionsBuilder<ServiceDbContext>().UseNpgsql(connection.ConnectionString, x => x.EnableRetryOnFailure()).Options;
        var cache = new RecordingCache();
        Guid auditorId, pricingId, userId;
        try
        {
            await using (var db = new ServiceDbContext(options))
            {
                await db.Database.EnsureCreatedAsync();
                var maintenance = Scope.Create("auth.database-maintenance.manage", "Maintenance", null);
                var maintenanceRole = Role.Create("Existing maintenance role", null);
                maintenanceRole.AssignScope(maintenance.Id);
                db.Scopes.Add(maintenance);
                db.Roles.Add(maintenanceRole);
                var read = Scope.Create("auth.sessions.view", "Session read", null);
                var pricing = Scope.Create("auth.users.impersonate", "Impersonation start", null);
                var entity = Scope.Create("auth.users.profile.view", "Administrative profile read", null);
                var auditor = Role.Create("Session reader", null);
                auditor.AssignScope(read.Id);
                var seller = Role.Create("Impersonation starter", null);
                seller.AssignScope(pricing.Id);
                var user = User.Create("session-security-test", "session-security-test@example.test", "Session security test", UserType.Internal, "unused-test-hash", null);
                user.AssignRole(seller.Id);
                user.AssignScope(entity.Id);
                db.Scopes.AddRange(read, pricing, entity);
                db.Roles.AddRange(auditor, seller);
                db.Users.Add(user);
                await db.SaveChangesAsync();
                auditorId = auditor.Id; pricingId = seller.Id; userId = user.Id;
            }
            await using (var db = new ServiceDbContext(options)) await Seed(db, cache);
            await using (var db = new ServiceDbContext(options))
            {
                var maintenanceRole = await db.Roles.SingleAsync(r => r.Name == "Existing maintenance role");
                var maintenanceCodes = await (from g in db.RoleScopes join s in db.Scopes on g.ScopeId equals s.Id
                    where g.RoleId == maintenanceRole.Id select s.Code).ToArrayAsync();
                CollectionAssert.AreEquivalent(new[] { "auth.database-maintenance.manage", "dhole.auth.database-maintenance.catalog.view", "dhole.auth.database-maintenance.truncate", "dhole.auth.database-maintenance.reseed-environment" }, maintenanceCodes);
                var truncate = await db.Scopes.SingleAsync(s => s.Code == "dhole.auth.database-maintenance.truncate");
                await db.RoleScopes.Where(g => g.RoleId == maintenanceRole.Id && g.ScopeId == truncate.Id).ExecuteDeleteAsync();
                var grants = db.RoleScopes.Join(db.Scopes, g => g.ScopeId, s => s.Id, (g,s) => new { g.RoleId, s.Code });
                var audit = await grants.Where(x => x.RoleId == auditorId).Select(x => x.Code).ToArrayAsync();
                CollectionAssert.AreEquivalent(new[] { "auth.sessions.view", "dhole.auth.sessions.view", "dhole.auth.sessions.view-active" }, audit);
                var seller = await grants.Where(x => x.RoleId == pricingId).Select(x => x.Code).ToArrayAsync();
                CollectionAssert.AreEquivalent(new[] { "auth.users.impersonate", "dhole.auth.users.impersonate" }, seller);
                var direct = await (from grant in db.UserScopes join scope in db.Scopes on grant.ScopeId equals scope.Id
                    where grant.UserId == userId select scope.Code).ToArrayAsync();
                CollectionAssert.AreEquivalent(new[] { "auth.users.profile.view", "dhole.auth.users.profile.view", "dhole.notifications.inbox.view", "dhole.notifications.inbox.unread-count.view", "dhole.notifications.inbox.mark-read", "dhole.notifications.inbox.mark-all-read", "dhole.notifications.hub.ticket.create", "dhole.notifications.hub.negotiate", "dhole.notifications.hub.connect", "dhole.notifications.hub.subscribe-resource", "dhole.notifications.hub.unsubscribe-resource", "dhole.config.catalog-items.select", "dhole.config.catalog-items.realtime-access", "dhole.auth.version-update-notifications.me.view", "dhole.auth.version-update-notifications.me.edit", "dhole.auth.users.realtime-access", "dhole.auth.profile.view", "dhole.auth.profile.preferences.edit", "dhole.auth.profile.images.view", "dhole.auth.profile.images.edit", "dhole.auth.profile.images.delete", "dhole.auth.system-access.view", "dhole.auth.account.password.edit", "dhole.pricing.lcl.view-route-rules", "dhole.pricing.lcl.calculate-cargo", "dhole.pricing.config.view-catalog", "dhole.pricing.config.view-health", "dhole.pricing.seller-visibility.view-rate-options", "dhole.pricing.rates.view-expired-update-approval" }, direct);
                Assert.IsTrue(cache.Removed.Contains(userId));
                var target = await db.Scopes.SingleAsync(x => x.Code == "dhole.auth.users.impersonate");
                await db.RoleScopes.Where(x => x.RoleId == pricingId && x.ScopeId == target.Id).ExecuteDeleteAsync();
            }
            await using (var db = new ServiceDbContext(options)) await Seed(db, cache);
            await using (var db = new ServiceDbContext(options))
            {
                var target = await db.Scopes.SingleAsync(x => x.Code == "dhole.auth.users.impersonate");
                Assert.IsFalse(await db.RoleScopes.AnyAsync(x => x.RoleId == pricingId && x.ScopeId == target.Id));
                Assert.AreEqual(1, await db.RoleScopes.CountAsync(x => x.RoleId == pricingId));
                var maintenanceRole = await db.Roles.SingleAsync(r => r.Name == "Existing maintenance role");
                var truncate = await db.Scopes.SingleAsync(s => s.Code == "dhole.auth.database-maintenance.truncate");
                Assert.IsFalse(await db.RoleScopes.AnyAsync(g => g.RoleId == maintenanceRole.Id && g.ScopeId == truncate.Id));
            }
        }
        finally
        {
            await using var db = new ServiceDbContext(options);
            await db.Database.EnsureDeletedAsync();
        }
    }
}
