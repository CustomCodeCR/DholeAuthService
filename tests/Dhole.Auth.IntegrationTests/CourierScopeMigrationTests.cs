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
public sealed class CourierScopeMigrationTests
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
    public async Task MigratesCustomizedRolesAndDirectGrantsOnceWithoutEscalation()
    {
        var connectionString = Environment.GetEnvironmentVariable("AUTH_IDENTITY_TEST_POSTGRES");
        if (string.IsNullOrWhiteSpace(connectionString)) Assert.Inconclusive("Requires isolated PostgreSQL CI database.");
        var connection = new NpgsqlConnectionStringBuilder(connectionString!) { Database = "auth_courier_test_" + Guid.NewGuid().ToString("N"), Pooling = false };
        var options = new DbContextOptionsBuilder<ServiceDbContext>().UseNpgsql(connection.ConnectionString, x => x.EnableRetryOnFailure()).Options;
        Guid roleId, userId, otherRoleId;
        var cache = new RecordingCache();
        try
        {
            await using (var db = new ServiceDbContext(options))
            {
                await db.Database.EnsureCreatedAsync();
                var oldRead = Scope.Create("courier.miami-locker.read", "Read", null);
                var oldCreate = Scope.Create("courier.miami-locker.create", "Create", null);
                var newDetail = Scope.Create("galago.courier.lockers.view-detail", "Detail", null);
                var other = Scope.Create("content.signatures.view", "Signatures", null);
                var role = Role.Create("Custom courier role", null);
                role.AssignScope(oldRead.Id);
                role.AssignScope(newDetail.Id);
                role.AssignScope(other.Id);
                var otherRole = Role.Create("Unrelated role", null);
                otherRole.AssignScope(other.Id);
                var user = User.Create("courier-test", "courier-test@example.test", "Courier test", UserType.Internal, "unused-test-hash", null);
                user.AssignRole(role.Id);
                user.AssignScope(oldCreate.Id);
                db.Scopes.AddRange(oldRead, oldCreate, newDetail, other);
                db.Roles.AddRange(role, otherRole);
                db.Users.Add(user);
                await db.SaveChangesAsync();
                roleId = role.Id; userId = user.Id; otherRoleId = otherRole.Id;
            }
            await using (var db = new ServiceDbContext(options)) await Seed(db, cache);
            await using (var db = new ServiceDbContext(options))
            {
                var roleCodes = await (from grant in db.RoleScopes
                    join scope in db.Scopes on grant.ScopeId equals scope.Id
                    where grant.RoleId == roleId select scope.Code).ToArrayAsync();
                CollectionAssert.AreEquivalent(new[] { "galago.courier.lockers.view", "galago.courier.lockers.view-detail",
                    "galago.courier.lockers.subscribe", "galago.courier.lockers.download-pdf", "content.signatures.view",
                    "dhole.content.signatures.view", "dhole.content.signatures.view-detail", "dhole.content.signatures.subscribe" }, roleCodes);
                var direct = await (from grant in db.UserScopes join scope in db.Scopes on grant.ScopeId equals scope.Id
                    where grant.UserId == userId select scope.Code).ToArrayAsync();
                CollectionAssert.AreEquivalent(new[] { "galago.courier.lockers.create", "galago.courier.lockers.lookup-taxpayer", "dhole.notifications.inbox.view", "dhole.notifications.inbox.unread-count.view", "dhole.notifications.inbox.mark-read", "dhole.notifications.inbox.mark-all-read", "dhole.notifications.hub.ticket.create", "dhole.notifications.hub.negotiate", "dhole.notifications.hub.connect", "dhole.notifications.hub.subscribe-resource", "dhole.notifications.hub.unsubscribe-resource", "dhole.config.catalog-items.select", "dhole.config.catalog-items.realtime-access", "dhole.auth.version-update-notifications.me.view", "dhole.auth.version-update-notifications.me.edit", "dhole.auth.users.realtime-access", "dhole.auth.profile.view", "dhole.auth.profile.preferences.edit", "dhole.auth.profile.images.view", "dhole.auth.profile.images.edit", "dhole.auth.profile.images.delete", "dhole.auth.system-access.view", "dhole.auth.account.password.edit", "dhole.pricing.lcl.view-route-rules", "dhole.pricing.lcl.calculate-cargo", "dhole.pricing.config.view-catalog", "dhole.pricing.config.view-health", "dhole.pricing.seller-visibility.view-rate-options", "dhole.pricing.rates.view-expired-update-approval" }, direct);
                var otherRoleCodes = await (from grant in db.RoleScopes join scope in db.Scopes on grant.ScopeId equals scope.Id
                    where grant.RoleId == otherRoleId select scope.Code).ToArrayAsync();
                CollectionAssert.AreEquivalent(new[] { "content.signatures.view", "dhole.content.signatures.view",
                    "dhole.content.signatures.view-detail", "dhole.content.signatures.subscribe" }, otherRoleCodes);
                Assert.IsTrue(await db.UserRoles.AnyAsync(x => x.UserId == userId && x.RoleId == roleId));
                Assert.IsFalse(await db.Scopes.AnyAsync(x => x.Code.StartsWith("courier.miami-locker.")));
                Assert.IsTrue(cache.Removed.Contains(userId));
                var pdfId = await db.Scopes.Where(x => x.Code == "galago.courier.lockers.download-pdf").Select(x => x.Id).SingleAsync();
                await db.RoleScopes.Where(x => x.RoleId == roleId && x.ScopeId == pdfId).ExecuteDeleteAsync();
            }
            await using (var db = new ServiceDbContext(options)) await Seed(db, cache);
            await using (var db = new ServiceDbContext(options))
            {
                var pdfId = await db.Scopes.Where(x => x.Code == "galago.courier.lockers.download-pdf").Select(x => x.Id).SingleAsync();
                Assert.IsFalse(await db.RoleScopes.AnyAsync(x => x.RoleId == roleId && x.ScopeId == pdfId));
                Assert.AreEqual(7, await db.RoleScopes.CountAsync(x => x.RoleId == roleId));
                Assert.AreEqual(23, await db.UserScopes.CountAsync(x => x.UserId == userId));
            }
        }
        finally
        {
            await using var db = new ServiceDbContext(options);
            await db.Database.EnsureDeletedAsync();
        }
    }
}
