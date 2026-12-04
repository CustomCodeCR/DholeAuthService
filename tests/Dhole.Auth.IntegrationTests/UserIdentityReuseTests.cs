using Dhole.Auth.Domain.Users.Entities;
using Dhole.Auth.Persistence.DbContexts;
using Dhole.Auth.Persistence.Migrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;
using Npgsql;

namespace Dhole.Auth.IntegrationTests;

[TestClass]
public sealed class UserIdentityReuseTests
{
    private static ServiceDbContext CreateContext(string connectionString) =>
        new(new DbContextOptionsBuilder<ServiceDbContext>()
            .UseNpgsql(connectionString).Options);

    [TestMethod]
    public void Identity_indexes_are_unique_only_for_non_deleted_users()
    {
        using var db = CreateContext("Host=localhost;Database=unused;Username=unused");
        var entity = db.GetService<IDesignTimeModel>().Model.FindEntityType(typeof(User))!;
        foreach (var property in new[] { nameof(User.Email), nameof(User.UserName) })
        {
            var index = entity.GetIndexes().Single(i => i.Properties.Count == 1 &&
                i.Properties[0].Name == property);
            Assert.IsTrue(index.IsUnique);
            Assert.AreEqual("NOT is_deleted", index.GetFilter());
        }
    }

    [TestMethod]
    public async Task Migration_releases_old_identities_for_create_and_update_but_blocks_live_duplicates()
    {
        var connectionString = Environment.GetEnvironmentVariable("AUTH_IDENTITY_TEST_POSTGRES");
        if (string.IsNullOrWhiteSpace(connectionString))
            Assert.Inconclusive("Requires the dedicated PostgreSQL integration database.");

        await using var db = CreateContext(connectionString!);
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();
        await using var tx = await connection.BeginTransactionAsync();

        async Task Execute(string sql)
        {
            await using var command = new NpgsqlCommand(sql, connection, tx);
            await command.ExecuteNonQueryAsync();
        }

        await Execute("""
            CREATE SCHEMA auth;
            CREATE TABLE auth."Users" (id integer PRIMARY KEY, user_name text NOT NULL,
                email text NOT NULL, is_deleted boolean NOT NULL DEFAULT false);
            CREATE UNIQUE INDEX "IX_Users_email" ON auth."Users" (email);
            CREATE UNIQUE INDEX "IX_Users_user_name" ON auth."Users" (user_name);
            INSERT INTO auth."Users" VALUES (1, 'former', 'former@example.test', true),
                (2, 'replacement', 'replacement@example.test', false),
                (3, 'old-create', 'old-create@example.test', true);
            """);

        var migration = new ReuseDeletedUserIdentities();
        var generator = db.GetService<IMigrationsSqlGenerator>();
        foreach (var command in generator.Generate(migration.UpOperations))
            await Execute(command.CommandText);

        await Execute("""
            UPDATE auth."Users" SET user_name='former', email='former@example.test' WHERE id=2;
            INSERT INTO auth."Users" VALUES (4, 'old-create', 'old-create@example.test', false);
            """);

        async Task RejectDuplicate(string sql, string index)
        {
            await tx.SaveAsync("duplicate");
            var error = await Assert.ThrowsExactlyAsync<PostgresException>(() => Execute(sql));
            Assert.AreEqual(PostgresErrorCodes.UniqueViolation, error.SqlState);
            Assert.AreEqual(index, error.ConstraintName);
            await tx.RollbackAsync("duplicate");
        }

        await RejectDuplicate("""INSERT INTO auth."Users" VALUES (5, 'former', 'other@example.test', false)""",
            "IX_Users_user_name");
        await RejectDuplicate("""INSERT INTO auth."Users" VALUES (5, 'other', 'former@example.test', false)""",
            "IX_Users_email");

        await Execute("""UPDATE auth."Users" SET is_deleted=true WHERE id=2""");
        await Execute("""INSERT INTO auth."Users" VALUES (5, 'former', 'former@example.test', false)""");
        await using var history = new NpgsqlCommand(
            """SELECT count(*) FROM auth."Users" WHERE user_name='former' AND is_deleted""", connection, tx);
        Assert.AreEqual(2L, (long)(await history.ExecuteScalarAsync())!);
        await tx.RollbackAsync();
    }
}
