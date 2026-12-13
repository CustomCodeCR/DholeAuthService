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
public sealed class SrmRouteFollowupScopeMigrationTests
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
    public async Task SrmRouteAndFollowupGrantsRemainIndependentAfterReseed()
    {
        var cs = Environment.GetEnvironmentVariable("AUTH_IDENTITY_TEST_POSTGRES");
        if (string.IsNullOrWhiteSpace(cs)) Assert.Inconclusive("Requires isolated PostgreSQL CI database.");
        var connection = new NpgsqlConnectionStringBuilder(cs!) { Database = "auth_srm_route_test_" + Guid.NewGuid().ToString("N"), Pooling = false };
        var options = new DbContextOptionsBuilder<ServiceDbContext>().UseNpgsql(connection.ConnectionString, x => x.EnableRetryOnFailure()).Options;
        var cache = new RecordingCache();
        Guid auditorId, pricingId, userId;
        try
        {
            await using (var db = new ServiceDbContext(options))
            {
                await db.Database.EnsureCreatedAsync();
                var read = Scope.Create("srm.supplier.read", "Catalog group read", null);
                var pricing = Scope.Create("srm.supplier.update", "Supplier edit", null);
                var entity = read;
                var auditor = Role.Create("SRM reader", null);
                auditor.AssignScope(read.Id);
                var seller = Role.Create("SRM route editor", null);
                seller.AssignScope(pricing.Id);
                var user = User.Create("srm-route-test", "srm-route-test@example.test", "SRM test", UserType.Internal, "unused-test-hash", null);
                user.AssignRole(seller.Id);
                user.AssignScope(entity.Id);
                db.Scopes.AddRange(read, pricing);
                db.Roles.AddRange(auditor, seller);
                db.Users.Add(user);
                await db.SaveChangesAsync();
                auditorId = auditor.Id; pricingId = seller.Id; userId = user.Id;
            }
            await using (var db = new ServiceDbContext(options)) await Seed(db, cache);
            await using (var db = new ServiceDbContext(options))
            {
                var grants = db.RoleScopes.Join(db.Scopes, g => g.ScopeId, s => s.Id, (g,s) => new { g.RoleId, s.Code });
                var audit = await grants.Where(x => x.RoleId == auditorId).Select(x => x.Code).ToArrayAsync();
                CollectionAssert.AreEquivalent(new[] { "srm.supplier.read", "dhole.config.srm.supplier-types.view", "dhole.config.srm.legacy-partners.view", "dhole.config.srm.hacienda.lookup", "dhole.config.srm.supplier-followups.view", "dhole.config.srm.supplier-routes.view", "dhole.config.srm.suppliers.view" }, audit);
                var seller = await grants.Where(x => x.RoleId == pricingId).Select(x => x.Code).ToArrayAsync();
                CollectionAssert.AreEquivalent(new[] { "srm.supplier.update", "dhole.config.srm.supplier-followups.create", "dhole.config.srm.supplier-routes.create", "dhole.config.srm.supplier-routes.edit", "dhole.config.srm.supplier-routes.delete", "dhole.config.srm.suppliers.edit" }, seller);
                var direct = await (from grant in db.UserScopes join scope in db.Scopes on grant.ScopeId equals scope.Id
                    where grant.UserId == userId select scope.Code).ToArrayAsync();
                CollectionAssert.AreEquivalent(new[] { "srm.supplier.read", "dhole.config.srm.supplier-types.view", "dhole.config.srm.legacy-partners.view", "dhole.config.srm.hacienda.lookup", "dhole.config.srm.supplier-followups.view", "dhole.config.srm.supplier-routes.view", "dhole.config.srm.suppliers.view", "dhole.notifications.inbox.view", "dhole.notifications.inbox.unread-count.view", "dhole.notifications.inbox.mark-read", "dhole.notifications.inbox.mark-all-read", "dhole.notifications.hub.ticket.create", "dhole.notifications.hub.negotiate", "dhole.notifications.hub.connect", "dhole.notifications.hub.subscribe-resource", "dhole.notifications.hub.unsubscribe-resource", "dhole.config.catalog-items.select", "dhole.config.catalog-items.realtime-access", "dhole.auth.version-update-notifications.me.view", "dhole.auth.version-update-notifications.me.edit", "dhole.auth.users.realtime-access", "dhole.auth.profile.view", "dhole.auth.profile.preferences.edit", "dhole.auth.profile.images.view", "dhole.auth.profile.images.edit", "dhole.auth.profile.images.delete", "dhole.auth.system-access.view", "dhole.auth.account.password.edit", "dhole.pricing.lcl.view-route-rules", "dhole.pricing.lcl.calculate-cargo", "dhole.pricing.config.view-catalog", "dhole.pricing.config.view-health", "dhole.pricing.seller-visibility.view-rate-options", "dhole.pricing.rates.view-expired-update-approval" }, direct);
                Assert.IsTrue(cache.Removed.Contains(userId));
                var target = await db.Scopes.SingleAsync(x => x.Code == "dhole.config.srm.supplier-routes.delete");
                await db.RoleScopes.Where(x => x.RoleId == pricingId && x.ScopeId == target.Id).ExecuteDeleteAsync();
            }
            await using (var db = new ServiceDbContext(options)) await Seed(db, cache);
            await using (var db = new ServiceDbContext(options))
            {
                var target = await db.Scopes.SingleAsync(x => x.Code == "dhole.config.srm.supplier-routes.delete");
                Assert.IsFalse(await db.RoleScopes.AnyAsync(x => x.RoleId == pricingId && x.ScopeId == target.Id));
                Assert.AreEqual(5, await db.RoleScopes.CountAsync(x => x.RoleId == pricingId));
            }
        }
        finally
        {
            await using var db = new ServiceDbContext(options);
            await db.Database.EnsureDeletedAsync();
        }
    }
}
