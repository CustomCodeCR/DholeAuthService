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
public sealed class GranularScopeMigrationTests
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
    public async Task RetainedSharedGrantsMigrateOnceWithoutGivingUnrelatedActions()
    {
        var connectionString = Environment.GetEnvironmentVariable("AUTH_IDENTITY_TEST_POSTGRES");
        if (string.IsNullOrWhiteSpace(connectionString)) Assert.Inconclusive("Requires isolated PostgreSQL CI database.");
        var connection = new NpgsqlConnectionStringBuilder(connectionString!) { Database = "auth_granular_test_" + Guid.NewGuid().ToString("N"), Pooling = false };
        var options = new DbContextOptionsBuilder<ServiceDbContext>().UseNpgsql(connection.ConnectionString, x => x.EnableRetryOnFailure()).Options;
        Guid roleId, userId, otherId;
        var cache = new RecordingCache();
        try
        {
            await using (var db = new ServiceDbContext(options))
            {
                await db.Database.EnsureCreatedAsync();
                var read = Scope.Create("notifications.messages.view", "Messages", null);
                var manage = Scope.Create("notifications.templates.manage", "Templates", null);
                var aiRead = Scope.Create("ai.execution.view", "AI view", null);
                var aiCancel = Scope.Create("ai.execution.cancel", "AI cancel", null);
                var history = Scope.Create("notifications.history.view", "Notification history", null);
                var role = Role.Create("Existing notification operator", null);
                role.AssignScope(read.Id);
                role.AssignScope(manage.Id);
                var other = Role.Create("Existing AI reader", null);
                other.AssignScope(aiRead.Id);
                var user = User.Create("granular-test", "granular-test@example.test", "Granular test", UserType.Internal, "unused-test-hash", null);
                user.AssignRole(role.Id);
                user.AssignScope(aiCancel.Id);
                user.AssignScope(history.Id);
                db.Scopes.AddRange(read, manage, aiRead, aiCancel, history);
                db.Roles.AddRange(role, other);
                db.Users.Add(user);
                await db.SaveChangesAsync();
                roleId = role.Id; userId = user.Id; otherId = other.Id;
            }
            await using (var db = new ServiceDbContext(options)) await Seed(db, cache);
            await using (var db = new ServiceDbContext(options))
            {
                var roleCodes = await (from grant in db.RoleScopes join scope in db.Scopes on grant.ScopeId equals scope.Id
                    where grant.RoleId == roleId select scope.Code).ToArrayAsync();
                CollectionAssert.AreEquivalent(new[] { "notifications.messages.view", "notifications.templates.manage",
                    "dhole.notifications.templates.view", "dhole.notifications.templates.view-detail",
                    "dhole.notifications.messages.view", "dhole.notifications.messages.view-detail",
                    "dhole.notifications.templates.create", "dhole.notifications.templates.edit",
                    "dhole.notifications.templates.set-active", "dhole.notifications.templates.delete" }, roleCodes);
                var otherCodes = await (from grant in db.RoleScopes join scope in db.Scopes on grant.ScopeId equals scope.Id
                    where grant.RoleId == otherId select scope.Code).ToArrayAsync();
                CollectionAssert.AreEquivalent(new[] { "ai.execution.view", "dhole.data-extraction.queue.view-overview",
                    "dhole.data-extraction.queue-jobs.view", "dhole.ai.executions.view", "dhole.ai.executions.view-detail", "dhole.ai.operations.view-state", "dhole.ai.jobs.search" }, otherCodes);
                var direct = await (from grant in db.UserScopes join scope in db.Scopes on grant.ScopeId equals scope.Id
                    where grant.UserId == userId select scope.Code).ToArrayAsync();
                CollectionAssert.AreEquivalent(new[] { "ai.execution.cancel", "dhole.data-extraction.queue-jobs.retry", "dhole.ai.executions.cancel", "dhole.ai.jobs.cancel", "dhole.ai.jobs.retry", "dhole.ai.redis.clear-pending", "dhole.ai.redis.trim", "dhole.ai.mongo.purge-execution-snapshots", "dhole.ai.ollama.unload-model",
                    "notifications.history.view", "dhole.notifications.history.entity.view", "dhole.notifications.history.recipient.view", "dhole.notifications.inbox.view", "dhole.notifications.inbox.unread-count.view", "dhole.notifications.inbox.mark-read", "dhole.notifications.inbox.mark-all-read", "dhole.notifications.hub.ticket.create", "dhole.notifications.hub.negotiate", "dhole.notifications.hub.connect", "dhole.notifications.hub.subscribe-resource", "dhole.notifications.hub.unsubscribe-resource", "dhole.config.catalog-items.select", "dhole.config.catalog-items.realtime-access", "dhole.auth.version-update-notifications.me.view", "dhole.auth.version-update-notifications.me.edit", "dhole.auth.users.realtime-access", "dhole.auth.profile.view", "dhole.auth.profile.preferences.edit", "dhole.auth.profile.images.view", "dhole.auth.profile.images.edit", "dhole.auth.profile.images.delete", "dhole.auth.system-access.view", "dhole.auth.account.password.edit", "dhole.pricing.lcl.view-route-rules", "dhole.pricing.lcl.calculate-cargo", "dhole.pricing.config.view-catalog", "dhole.pricing.config.view-health", "dhole.pricing.seller-visibility.view-rate-options", "dhole.pricing.rates.view-expired-update-approval" }, direct);
                Assert.IsTrue(cache.Removed.Contains(userId));
                Assert.IsTrue(await db.UserRoles.AnyAsync(x => x.UserId == userId && x.RoleId == roleId));
                var target = await db.Scopes.SingleAsync(x => x.Code == "dhole.notifications.templates.delete");
                await db.RoleScopes.Where(x => x.RoleId == roleId && x.ScopeId == target.Id).ExecuteDeleteAsync();
            }
            await using (var db = new ServiceDbContext(options)) await Seed(db, cache);
            await using (var db = new ServiceDbContext(options))
            {
                var id = await db.Scopes.Where(x => x.Code == "dhole.notifications.templates.delete").Select(x => x.Id).SingleAsync();
                Assert.IsFalse(await db.RoleScopes.AnyAsync(x => x.RoleId == roleId && x.ScopeId == id));
                Assert.AreEqual(9, await db.RoleScopes.CountAsync(x => x.RoleId == roleId));
                Assert.AreEqual(39, await db.UserScopes.CountAsync(x => x.UserId == userId));
            }
        }
        finally
        {
            await using var db = new ServiceDbContext(options);
            await db.Database.EnsureDeletedAsync();
        }
    }

    [TestMethod]
    public async Task MultipleDashboardMutationGrantsConvergeWithoutDuplicatesOrRevocationResurrection()
    {
        var connectionString = Environment.GetEnvironmentVariable("AUTH_IDENTITY_TEST_POSTGRES");
        if (string.IsNullOrWhiteSpace(connectionString)) Assert.Inconclusive("Requires isolated PostgreSQL CI database.");
        var connection = new NpgsqlConnectionStringBuilder(connectionString!) { Database = "auth_analytics_test_" + Guid.NewGuid().ToString("N"), Pooling = false };
        var options = new DbContextOptionsBuilder<ServiceDbContext>().UseNpgsql(connection.ConnectionString, x => x.EnableRetryOnFailure()).Options;
        var cache = new RecordingCache();
        Guid roleId, readRoleId, userId;
        try
        {
            await using (var db = new ServiceDbContext(options))
            {
                await db.Database.EnsureCreatedAsync();
                var read = Scope.Create("analytics.dashboard.view", "Read", null);
                var create = Scope.Create("analytics.dashboard.create", "Create", null);
                var edit = Scope.Create("analytics.dashboard.edit", "Edit", null);
                var delete = Scope.Create("analytics.dashboard.delete", "Delete", null);
                var role = Role.Create("Dashboard writer", null);
                var readRole = Role.Create("Dashboard reader", null);
                foreach (var scope in new[] { read, create, edit, delete }) role.AssignScope(scope.Id);
                readRole.AssignScope(read.Id);
                var user = User.Create("analytics-migration", "analytics-migration@example.test", "Analytics", UserType.Internal, "unused-test-hash", null);
                user.AssignRole(role.Id);
                user.AssignScope(create.Id); user.AssignScope(edit.Id); user.AssignScope(delete.Id);
                db.Scopes.AddRange(read, create, edit, delete);
                db.Roles.AddRange(role, readRole);
                db.Users.Add(user);
                await db.SaveChangesAsync();
                roleId = role.Id; readRoleId = readRole.Id; userId = user.Id;
            }
            await using (var db = new ServiceDbContext(options)) await Seed(db, cache);
            await using (var db = new ServiceDbContext(options))
            {
                var id = await db.Scopes.Where(x => x.Code == "dhole.analytics.workspace.save").Select(x => x.Id).SingleAsync();
                Assert.AreEqual(1, await db.RoleScopes.CountAsync(x => x.RoleId == roleId && x.ScopeId == id));
                Assert.AreEqual(1, await db.UserScopes.CountAsync(x => x.UserId == userId && x.ScopeId == id));
                Assert.AreEqual(0, await db.RoleScopes.CountAsync(x => x.RoleId == readRoleId && x.ScopeId == id));
                Assert.IsTrue(cache.Removed.Contains(userId));
                await db.RoleScopes.Where(x => x.RoleId == roleId && x.ScopeId == id).ExecuteDeleteAsync();
                await db.UserScopes.Where(x => x.UserId == userId && x.ScopeId == id).ExecuteDeleteAsync();
            }
            await using (var db = new ServiceDbContext(options)) await Seed(db, cache);
            await using (var db = new ServiceDbContext(options))
            {
                var id = await db.Scopes.Where(x => x.Code == "dhole.analytics.workspace.save").Select(x => x.Id).SingleAsync();
                Assert.AreEqual(0, await db.RoleScopes.CountAsync(x => x.RoleId == roleId && x.ScopeId == id));
                Assert.AreEqual(0, await db.UserScopes.CountAsync(x => x.UserId == userId && x.ScopeId == id));
            }
        }
        finally
        {
            await using var db = new ServiceDbContext(options);
            await db.Database.EnsureDeletedAsync();
        }
    }
}
