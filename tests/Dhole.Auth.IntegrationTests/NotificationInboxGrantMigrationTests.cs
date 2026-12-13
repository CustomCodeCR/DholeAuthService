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
public sealed class NotificationInboxGrantMigrationTests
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
    public async Task ExistingAndFutureUsersGetRevocableBaselineGrants()
    {
        var connectionString = Environment.GetEnvironmentVariable("AUTH_IDENTITY_TEST_POSTGRES");
        if (string.IsNullOrWhiteSpace(connectionString)) Assert.Inconclusive("Requires isolated PostgreSQL CI database.");
        var connection = new NpgsqlConnectionStringBuilder(connectionString!) { Database = "auth_inbox_test_" + Guid.NewGuid().ToString("N"), Pooling = false };
        var options = new DbContextOptionsBuilder<ServiceDbContext>().UseNpgsql(connection.ConnectionString, x => x.EnableRetryOnFailure()).Options;
        var cache = new RecordingCache();
        var expected = new[] { "dhole.notifications.inbox.view", "dhole.notifications.inbox.unread-count.view", "dhole.notifications.inbox.mark-read", "dhole.notifications.inbox.mark-all-read", "dhole.notifications.hub.ticket.create", "dhole.notifications.hub.negotiate", "dhole.notifications.hub.connect", "dhole.notifications.hub.subscribe-resource", "dhole.notifications.hub.unsubscribe-resource", "dhole.config.catalog-items.select", "dhole.config.catalog-items.realtime-access", "dhole.auth.version-update-notifications.me.view", "dhole.auth.version-update-notifications.me.edit", "dhole.auth.users.realtime-access", "dhole.auth.profile.view", "dhole.auth.profile.preferences.edit", "dhole.auth.profile.images.view", "dhole.auth.profile.images.edit", "dhole.auth.profile.images.delete", "dhole.auth.system-access.view", "dhole.auth.account.password.edit", "dhole.pricing.lcl.view-route-rules", "dhole.pricing.lcl.calculate-cargo", "dhole.pricing.config.view-catalog", "dhole.pricing.config.view-health", "dhole.pricing.seller-visibility.view-rate-options", "dhole.pricing.rates.view-expired-update-approval" };
        try
        {
            Guid oldId, newId;
            await using (var db = new ServiceDbContext(options))
            {
                await db.Database.EnsureCreatedAsync();
                var user = User.Create("old-inbox", "old-inbox@example.test", "Old", UserType.Internal, "unused-test-hash", null);
                db.Users.Add(user);
                await db.SaveChangesAsync();
                oldId = user.Id;
            }
            await using (var db = new ServiceDbContext(options)) await Seed(db, cache);
            Assert.IsTrue(cache.Removed.Contains(oldId));
            await using (var db = new ServiceDbContext(options))
            {
                var user = User.Create("new-inbox", "new-inbox@example.test", "New", UserType.External, "unused-test-hash", null);
                db.Users.Add(user);
                await db.SaveChangesAsync();
                newId = user.Id;
                foreach (var id in new[] { oldId, newId })
                {
                    var codes = await (from grant in db.UserScopes join scope in db.Scopes on grant.ScopeId equals scope.Id
                        where grant.UserId == id select scope.Code).ToArrayAsync();
                    CollectionAssert.AreEquivalent(expected, codes);
                }
                var revoke = await db.Scopes.SingleAsync(s => s.Code == "dhole.auth.account.password.edit");
                await db.UserScopes.Where(x => x.UserId == oldId && x.ScopeId == revoke.Id).ExecuteDeleteAsync();
            }
            await using (var db = new ServiceDbContext(options)) await Seed(db, cache);
            await using (var db = new ServiceDbContext(options))
            {
                var codes = await (from grant in db.UserScopes join scope in db.Scopes on grant.ScopeId equals scope.Id
                    where grant.UserId == oldId select scope.Code).ToArrayAsync();
                CollectionAssert.AreEquivalent(expected.Where(code => code != "dhole.auth.account.password.edit").ToArray(), codes);
            }
        }
        finally
        {
            await using var db = new ServiceDbContext(options);
            await db.Database.EnsureDeletedAsync();
        }
    }
}
