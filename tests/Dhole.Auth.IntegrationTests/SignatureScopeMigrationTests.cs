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
public sealed class SignatureScopeMigrationTests
{
    private sealed class RecordingCache : IEffectivePermissionCache
    {
        public HashSet<Guid> Removed { get; } = [];
        public Task<EffectivePermissions?> GetAsync(Guid userId, CancellationToken cancellationToken = default) => Task.FromResult<EffectivePermissions?>(null);
        public Task SetAsync(EffectivePermissions permissions, TimeSpan expiration, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task RemoveAsync(Guid userId, CancellationToken cancellationToken = default) { Removed.Add(userId); return Task.CompletedTask; }
    }

    [TestMethod]
    public async Task SeedMigratesEquivalentGrantsAndRetiresLegacyScopesWithoutDuplicates()
    {
        var connectionString = Environment.GetEnvironmentVariable("AUTH_IDENTITY_TEST_POSTGRES");
        if (string.IsNullOrWhiteSpace(connectionString)) Assert.Inconclusive("Requires isolated PostgreSQL CI database.");
        var builder = new NpgsqlConnectionStringBuilder(connectionString!) { Database = "auth_signature_test_" + Guid.NewGuid().ToString("N"), Pooling = false };
        var options = new DbContextOptionsBuilder<ServiceDbContext>().UseNpgsql(builder.ConnectionString, npgsql => npgsql.EnableRetryOnFailure()).Options;
        try
        {
            Guid userId, roleId, oldViewId, existingEditId, directAssignmentId;
            await using (var db = new ServiceDbContext(options))
            {
                await db.Database.EnsureCreatedAsync();
                var view = Scope.Create("cms.view", "Legacy view", null);
                var edit = Scope.Create("cms.edit", "Legacy edit", null);
                var oldPublish = Scope.Create("cms.publish", "Legacy publish", null);
                var newEdit = Scope.Create("content.signatures.edit", "New edit", null);
                var role = Role.Create("Signature test role", null);
                role.AssignScope(edit.Id);
                role.AssignScope(newEdit.Id);
                role.AssignScope(oldPublish.Id);
                var user = User.Create("scope-test", "scope-test@example.test", "Scope test", UserType.Internal, "unused-test-hash", null);
                user.AssignScope(view.Id);
                user.AssignScope(oldPublish.Id);
                user.AssignRole(role.Id);
                db.Scopes.AddRange(view, edit, oldPublish, newEdit);
                db.Roles.Add(role);
                db.Users.Add(user);
                await db.SaveChangesAsync();
                userId = user.Id; roleId = role.Id; oldViewId = view.Id; existingEditId = newEdit.Id;
                directAssignmentId = user.Scopes.Single(s => s.ScopeId == oldViewId).Id;
            }
            var cache = new RecordingCache();
            await using (var db = new ServiceDbContext(options))
            {
                var seeder = new DatabaseSeeder(db, null!, cache, Options.Create(new SuperAdminSeedOptions()));
                Assert.IsTrue(db.Database.CreateExecutionStrategy().RetriesOnFailure);
                var method = typeof(DatabaseSeeder).GetMethod("SeedScopesAsync", BindingFlags.Instance | BindingFlags.NonPublic)!;
                await (Task)method.Invoke(seeder, [CancellationToken.None])!;
            }
            await using (var db = new ServiceDbContext(options))
            {
                Assert.IsFalse(await db.Scopes.AnyAsync(x => x.Code.StartsWith("cms.")));
                var view = await db.Scopes.SingleAsync(x => x.Code == "content.signatures.view");
                Assert.AreEqual(oldViewId, view.Id);
                Assert.AreEqual(directAssignmentId, (await db.UserScopes.SingleAsync(x => x.UserId == userId && x.ScopeId == oldViewId)).Id);
                Assert.AreEqual(existingEditId, (await db.RoleScopes.SingleAsync(x => x.RoleId == roleId && x.ScopeId == existingEditId)).ScopeId);
                Assert.AreEqual(4, await db.Scopes.CountAsync(x => x.Code.StartsWith("content.signatures.")));
                var directCodes = await (from grant in db.UserScopes join scope in db.Scopes on grant.ScopeId equals scope.Id
                    where grant.UserId == userId select scope.Code).ToArrayAsync();
                CollectionAssert.AreEquivalent(new[] { "content.signatures.view", "dhole.content.signatures.view",
                    "dhole.content.signatures.view-detail", "dhole.content.signatures.subscribe", "dhole.notifications.inbox.view", "dhole.notifications.inbox.unread-count.view", "dhole.notifications.inbox.mark-read", "dhole.notifications.inbox.mark-all-read", "dhole.notifications.hub.ticket.create", "dhole.notifications.hub.negotiate", "dhole.notifications.hub.connect", "dhole.notifications.hub.subscribe-resource", "dhole.notifications.hub.unsubscribe-resource", "dhole.config.catalog-items.select", "dhole.config.catalog-items.realtime-access", "dhole.auth.version-update-notifications.me.view", "dhole.auth.version-update-notifications.me.edit", "dhole.auth.users.realtime-access", "dhole.auth.profile.view", "dhole.auth.profile.preferences.edit", "dhole.auth.profile.images.view", "dhole.auth.profile.images.edit", "dhole.auth.profile.images.delete", "dhole.auth.system-access.view", "dhole.auth.account.password.edit", "dhole.pricing.lcl.view-route-rules", "dhole.pricing.lcl.calculate-cargo", "dhole.pricing.config.view-catalog", "dhole.pricing.config.view-health", "dhole.pricing.seller-visibility.view-rate-options", "dhole.pricing.rates.view-expired-update-approval" }, directCodes);
                var roleCodes = await (from grant in db.RoleScopes join scope in db.Scopes on grant.ScopeId equals scope.Id
                    where grant.RoleId == roleId select scope.Code).ToArrayAsync();
                CollectionAssert.AreEquivalent(new[] { "content.signatures.edit", "dhole.content.signatures.edit" }, roleCodes);
                Assert.AreEqual(6, await db.Scopes.CountAsync(x => x.Code.StartsWith("dhole.content.signatures.")));
                Assert.IsTrue(cache.Removed.Contains(userId));
                var subscribeId = await db.Scopes.Where(x => x.Code == "dhole.content.signatures.subscribe").Select(x => x.Id).SingleAsync();
                await db.UserScopes.Where(x => x.UserId == userId && x.ScopeId == subscribeId).ExecuteDeleteAsync();
                var seeder = new DatabaseSeeder(db, null!, cache, Options.Create(new SuperAdminSeedOptions()));
                db.ChangeTracker.Clear();
                await (Task)typeof(DatabaseSeeder).GetMethod("SeedScopesAsync", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(seeder, [CancellationToken.None])!;
                Assert.AreEqual(4, await db.Scopes.CountAsync(x => x.Code.StartsWith("content.signatures.")));
                Assert.AreEqual(24, await db.UserScopes.CountAsync(x => x.UserId == userId));
                Assert.AreEqual(2, await db.RoleScopes.CountAsync(x => x.RoleId == roleId));
                Assert.IsFalse(await db.UserScopes.AnyAsync(x => x.UserId == userId && x.ScopeId == subscribeId));
            }
        }
        finally
        {
            await using var db = new ServiceDbContext(options);
            await db.Database.EnsureDeletedAsync();
        }
    }
}
