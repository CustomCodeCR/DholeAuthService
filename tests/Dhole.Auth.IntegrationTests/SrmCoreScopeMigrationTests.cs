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
public sealed class SrmCoreScopeMigrationTests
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
    public async Task CoreGrantsMigrateExactlyAndBankPermissionsRemainIndependent()
    {
        var cs = Environment.GetEnvironmentVariable("AUTH_IDENTITY_TEST_POSTGRES");
        if (string.IsNullOrWhiteSpace(cs)) Assert.Inconclusive("Requires isolated PostgreSQL CI database.");
        var connection = new NpgsqlConnectionStringBuilder(cs!) { Database = "auth_srm_core_" + Guid.NewGuid().ToString("N"), Pooling = false };
        var options = new DbContextOptionsBuilder<ServiceDbContext>().UseNpgsql(connection.ConnectionString, x => x.EnableRetryOnFailure()).Options;
        var cache = new RecordingCache();
        var cases = new[] {
            ("srm.supplier.read", new[] { "dhole.config.srm.suppliers.view", "dhole.config.srm.supplier-types.view", "dhole.config.srm.legacy-partners.view", "dhole.config.srm.hacienda.lookup", "dhole.config.srm.supplier-followups.view", "dhole.config.srm.supplier-routes.view" }),
            ("srm.supplier.create", new[] { "dhole.config.srm.suppliers.create", "dhole.config.srm.legacy-partners.import" }),
            ("srm.supplier.update", new[] { "dhole.config.srm.suppliers.edit", "dhole.config.srm.supplier-followups.create", "dhole.config.srm.supplier-routes.create", "dhole.config.srm.supplier-routes.edit", "dhole.config.srm.supplier-routes.delete" }),
            ("srm.supplier.archive", new[] { "dhole.config.srm.suppliers.delete" }),
            ("srm.supplier.bank.read", new[] { "dhole.config.srm.supplier-bank-accounts.view" }),
            ("srm.supplier.bank.manage", new[] { "dhole.config.srm.supplier-bank-accounts.edit" }),
            ("srm.performance.read", new[] { "dhole.config.srm.evaluations.view" }),
            ("srm.performance.manage", new[] { "dhole.config.srm.evaluations.create" }),
            ("srm.contract.read", new[] { "dhole.config.srm.contracts.view" }),
            ("srm.contract.manage", new[] { "dhole.config.srm.contracts.create" })
        };
        var identities = new List<(Guid RoleId, Guid UserId, string Old, string[] Expected)>();
        try
        {
            await using (var db = new ServiceDbContext(options))
            {
                await db.Database.EnsureCreatedAsync();
                for (var i = 0; i < cases.Length; i++)
                {
                    var (old, expected) = cases[i];
                    var scope = Scope.Create(old, old, null);
                    var role = Role.Create("SRM custom " + i, null);
                    role.AssignScope(scope.Id);
                    var user = User.Create("srm-core-" + i, $"srm-core-{i}@example.test", "SRM test", UserType.Internal, "unused-test-hash", null);
                    user.AssignScope(scope.Id);
                    user.AssignRole(role.Id);
                    db.Scopes.Add(scope);
                    db.Roles.Add(role);
                    db.Users.Add(user);
                    identities.Add((role.Id, user.Id, old, expected));
                }
                await db.SaveChangesAsync();
            }
            await using (var db = new ServiceDbContext(options)) await Seed(db, cache);
            await using (var db = new ServiceDbContext(options))
            {
                foreach (var row in identities)
                {
                    var role = await (from g in db.RoleScopes join s in db.Scopes on g.ScopeId equals s.Id where g.RoleId == row.RoleId select s.Code).ToArrayAsync();
                    var direct = await (from g in db.UserScopes join s in db.Scopes on g.ScopeId equals s.Id where g.UserId == row.UserId && (s.Code.StartsWith("srm.") || s.Code.StartsWith("dhole.config.srm.")) select s.Code).ToArrayAsync();
                    CollectionAssert.AreEquivalent(row.Expected.Append(row.Old).ToArray(), role);
                    CollectionAssert.AreEquivalent(row.Expected.Append(row.Old).ToArray(), direct);
                    Assert.IsTrue(cache.Removed.Contains(row.UserId));
                }
                var bank = identities.Single(x => x.Old == "srm.supplier.bank.manage");
                var target = await db.Scopes.SingleAsync(x => x.Code == "dhole.config.srm.supplier-bank-accounts.edit");
                await db.RoleScopes.Where(x => x.RoleId == bank.RoleId && x.ScopeId == target.Id).ExecuteDeleteAsync();
                await db.UserScopes.Where(x => x.UserId == bank.UserId && x.ScopeId == target.Id).ExecuteDeleteAsync();
            }
            await using (var db = new ServiceDbContext(options)) await Seed(db, cache);
            await using (var db = new ServiceDbContext(options))
            {
                var bank = identities.Single(x => x.Old == "srm.supplier.bank.manage");
                var target = await db.Scopes.SingleAsync(x => x.Code == "dhole.config.srm.supplier-bank-accounts.edit");
                Assert.IsFalse(await db.RoleScopes.AnyAsync(x => x.RoleId == bank.RoleId && x.ScopeId == target.Id));
                Assert.IsFalse(await db.UserScopes.AnyAsync(x => x.UserId == bank.UserId && x.ScopeId == target.Id));
            }
        }
        finally
        {
            await using var db = new ServiceDbContext(options);
            await db.Database.EnsureDeletedAsync();
        }
    }
}
