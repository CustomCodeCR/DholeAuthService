using Dhole.Auth.Persistence.DbContexts;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
namespace Dhole.Auth.Persistence.Migrations;

[DbContext(typeof(ServiceDbContext))]
[Migration("20261203191500_AddUserProfiles")]
public sealed class AddUserProfiles : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE TABLE auth."UserProfiles" (
                "UserId" uuid PRIMARY KEY REFERENCES auth."Users"(id) ON DELETE CASCADE,
                "Preferences" jsonb NOT NULL DEFAULT '{}'::jsonb CHECK (jsonb_typeof("Preferences") = 'object'),
                "Avatar" bytea NULL CHECK (octet_length("Avatar") <= 1048576),
                "Mascot" bytea NULL CHECK (octet_length("Mascot") <= 1048576),
                "Background" bytea NULL CHECK (octet_length("Background") <= 26214400),
                "AvatarVersion" bigint NOT NULL DEFAULT 0,
                "MascotVersion" bigint NOT NULL DEFAULT 0,
                "BackgroundVersion" bigint NOT NULL DEFAULT 0,
                "Revision" bigint NOT NULL DEFAULT 1,
                "UpdatedAtUtc" timestamptz NOT NULL DEFAULT now()
            );
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
        => migrationBuilder.DropTable(name: "UserProfiles", schema: "auth");
}
