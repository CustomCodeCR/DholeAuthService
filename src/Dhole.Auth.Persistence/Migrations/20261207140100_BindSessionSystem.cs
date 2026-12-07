using Dhole.Auth.Persistence.DbContexts;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
namespace Dhole.Auth.Persistence.Migrations;

[DbContext(typeof(ServiceDbContext))]
[Migration("20261207140100_BindSessionSystem")]
public sealed class BindSessionSystem : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            ALTER TABLE auth."Sessions" ADD COLUMN system_code varchar(20) NOT NULL DEFAULT 'erp' CHECK (system_code IN ('erp','courier','cloud','x4'));
            ALTER TABLE auth."Sessions" ALTER COLUMN system_code DROP DEFAULT;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
        => migrationBuilder.DropColumn(name: "system_code", table: "Sessions", schema: "auth");
}
