using Dhole.Auth.Persistence.DbContexts;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
namespace Dhole.Auth.Persistence.Migrations;

[DbContext(typeof(ServiceDbContext))]
[Migration("20261204083000_ReuseDeletedUserIdentities")]
public sealed class ReuseDeletedUserIdentities : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        foreach (var (name, column) in Indexes)
        {
            migrationBuilder.DropIndex(name: name, schema: "auth", table: "Users");
            migrationBuilder.CreateIndex(name: name, schema: "auth", table: "Users",
                column: column, unique: true, filter: "NOT is_deleted");
        }
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Do not erase history to roll back. If identities have been reused,
        // recreating the original indexes must fail transactionally.
        foreach (var (name, column) in Indexes)
        {
            migrationBuilder.DropIndex(name: name, schema: "auth", table: "Users");
            migrationBuilder.CreateIndex(name: name, schema: "auth", table: "Users",
                column: column, unique: true);
        }
    }

    private static readonly (string Name, string Column)[] Indexes =
    [
        ("IX_Users_email", "email"),
        ("IX_Users_user_name", "user_name")
    ];
}
