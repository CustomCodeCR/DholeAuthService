using Dhole.Auth.Persistence.DbContexts;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
namespace Dhole.Auth.Persistence.Migrations;

[DbContext(typeof(ServiceDbContext))]
[Migration("20261207140000_AddUserSystemAccess")]
public sealed class AddUserSystemAccess : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            ALTER TABLE auth."Users" ADD COLUMN system_access_mask integer NOT NULL DEFAULT 3 CHECK (system_access_mask BETWEEN 0 AND 15);
            ALTER TABLE auth."Users" ALTER COLUMN system_access_mask DROP DEFAULT;
            """);
    }
    protected override void Down(MigrationBuilder migrationBuilder)
        => migrationBuilder.DropColumn(name: "system_access_mask", table: "Users", schema: "auth");
}
