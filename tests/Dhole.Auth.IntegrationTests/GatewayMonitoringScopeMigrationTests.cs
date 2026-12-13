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
public sealed class GatewayMonitoringScopeMigrationTests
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
    public async Task ExistingMonitoringGrantsRemainSegregatedAfterMigration()
    {
        var cs = Environment.GetEnvironmentVariable("AUTH_IDENTITY_TEST_POSTGRES");
        if (string.IsNullOrWhiteSpace(cs)) Assert.Inconclusive("Requires isolated PostgreSQL CI database.");
        var connection = new NpgsqlConnectionStringBuilder(cs!) { Database = "auth_gateway_monitoring_test_" + Guid.NewGuid().ToString("N"), Pooling = false };
        var options = new DbContextOptionsBuilder<ServiceDbContext>().UseNpgsql(connection.ConnectionString, x => x.EnableRetryOnFailure()).Options;
        var cache = new RecordingCache();
        Guid auditorId, pricingId, userId;
        try
        {
            await using (var db = new ServiceDbContext(options))
            {
                await db.Database.EnsureCreatedAsync();
                var read = Scope.Create("monitoring.services.view", "Session read", null);
                var pricing = Scope.Create("auth.users.impersonate", "Impersonation start", null);
                var entity = Scope.Create("pricing.rate.view", "Unrelated pricing read", null);
                var auditor = Role.Create("Session reader", null);
                auditor.AssignScope(read.Id);
                var seller = Role.Create("Impersonation starter", null);
                seller.AssignScope(pricing.Id);
                var user = User.Create("gateway-monitoring-test", "gateway-monitoring-test@example.test", "Gateway monitoring test", UserType.Internal, "unused-test-hash", null);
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
                var grants = db.RoleScopes.Join(db.Scopes, g => g.ScopeId, s => s.Id, (g,s) => new { g.RoleId, s.Code });
                var audit = await grants.Where(x => x.RoleId == auditorId).Select(x => x.Code).ToArrayAsync();
                CollectionAssert.AreEquivalent(new[] { "monitoring.services.view", "dhole.gateway.monitoring.status.view", "dhole.gateway.monitoring.subscriptions.view", "dhole.gateway.monitoring.subscriptions.edit" }, audit);
                var seller = await grants.Where(x => x.RoleId == pricingId).Select(x => x.Code).ToArrayAsync();
                CollectionAssert.AreEquivalent(new[] { "auth.users.impersonate", "dhole.auth.users.impersonate" }, seller);
                var direct = await (from grant in db.UserScopes join scope in db.Scopes on grant.ScopeId equals scope.Id
                    where grant.UserId == userId select scope.Code).ToArrayAsync();
                CollectionAssert.AreEquivalent(new[] { "pricing.rate.view", "dhole.pricing.rate-comparisons.view", "dhole.pricing.rate-comparisons.view-detail", "dhole.auditlogs.pricing-rate-history.view", "dhole.pricing.rates.view-dashboard", "dhole.pricing.rates.view-detail", "dhole.pricing.rates.view-revisions", "dhole.pricing.rates.view-report-template", "dhole.pricing.rates.view-usd-crc", "dhole.pricing.rates.view-eur-usd", "dhole.pricing.rates.view-group", "dhole.pricing.rate-requests.view-by-rate", "dhole.pricing.rate-requests.view-history", "dhole.pricing.rate-requests.view-open", "dhole.pricing.own-lcl-consolidations.view", "dhole.pricing.own-lcl-consolidations.view-detail", "dhole.pricing.own-lcl-consolidations.view-quotes", "dhole.pricing.own-lcl-consolidations.view-fob-scenarios", "dhole.pricing.own-lcl-consolidations.view-pricing-lines", "dhole.pricing.own-lcl-automation.view-destination-preview", "dhole.pricing.own-lcl-automation.view-pricing-lines-preview", "dhole.pricing.own-lcl-automation.view-consolidation", "dhole.pricing.lcl-rate-sources.view-coloaders", "dhole.pricing.rates.view-comments", "dhole.pricing.rates.view-update-eligibility", "dhole.pricing.dynamics-sync.view-detail", "dhole.pricing.rates.view-list", "dhole.pricing.rates.realtime-access", "dhole.pricing.rates.view-crm-account", "dhole.pricing.rates.view-crm-account-dashboard", "dhole.pricing.rates.view-crm-lead", "dhole.pricing.rates.view-crm-lead-dashboard", "dhole.pricing.rates.view-crm-legacy-catalog", "dhole.pricing.rates.view-crm-legacy-candidates", "dhole.pricing.competitor-tariffs.view", "dhole.pricing.competitor-tariffs.view-matching", "dhole.pricing.competitor-tariffs.view-observations", "dhole.pricing.competitor-tariffs.view-detail", "dhole.pricing.lcl.view-rate-sources", "dhole.notifications.inbox.view", "dhole.notifications.inbox.unread-count.view", "dhole.notifications.inbox.mark-read", "dhole.notifications.inbox.mark-all-read", "dhole.notifications.hub.ticket.create", "dhole.notifications.hub.negotiate", "dhole.notifications.hub.connect", "dhole.notifications.hub.subscribe-resource", "dhole.notifications.hub.unsubscribe-resource", "dhole.config.catalog-items.select", "dhole.config.catalog-items.realtime-access", "dhole.auth.version-update-notifications.me.view", "dhole.auth.version-update-notifications.me.edit", "dhole.auth.users.realtime-access", "dhole.auth.profile.view", "dhole.auth.profile.preferences.edit", "dhole.auth.profile.images.view", "dhole.auth.profile.images.edit", "dhole.auth.profile.images.delete", "dhole.auth.system-access.view", "dhole.auth.account.password.edit", "dhole.pricing.lcl.view-route-rules", "dhole.pricing.lcl.calculate-cargo", "dhole.pricing.config.view-catalog", "dhole.pricing.config.view-health", "dhole.pricing.seller-visibility.view-rate-options", "dhole.pricing.rates.view-expired-update-approval" }, direct);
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
            }
        }
        finally
        {
            await using var db = new ServiceDbContext(options);
            await db.Database.EnsureDeletedAsync();
        }
    }
}
