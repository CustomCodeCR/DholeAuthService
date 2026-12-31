using Dhole.Auth.Persistence.DbContexts;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Dhole.Auth.Persistence.Migrations;

[DbContext(typeof(ServiceDbContext))]
[Migration("20261231220000_AddPersonalAppearanceThemes")]
public sealed class AddPersonalAppearanceThemes : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        CREATE TABLE auth."AppearanceBackgrounds" (
            "UserId" uuid NOT NULL REFERENCES auth."Users"(id) ON DELETE CASCADE,
            "Id" uuid NOT NULL,
            "Data" bytea NOT NULL CHECK (octet_length("Data") BETWEEN 1 AND 26214400),
            "Thumbnail" bytea NULL CHECK (octet_length("Thumbnail") BETWEEN 1 AND 262144),
            PRIMARY KEY ("UserId", "Id")
        );

        CREATE TABLE auth."AppearanceThemes" (
            "UserId" uuid NOT NULL REFERENCES auth."Users"(id) ON DELETE CASCADE,
            "Id" uuid NOT NULL,
            "Name" text NOT NULL CHECK (length("Name") BETWEEN 1 AND 120),
            "Theme" jsonb NOT NULL,
            "Background" jsonb NOT NULL,
            "BackgroundId" uuid NULL,
            "CreatedAt" timestamptz NOT NULL DEFAULT now(),
            "UpdatedAt" timestamptz NOT NULL DEFAULT now(),
            "Version" bigint NOT NULL DEFAULT 1,
            "LegacyOrigin" boolean NOT NULL DEFAULT false,
            PRIMARY KEY ("UserId", "Id"),
            FOREIGN KEY ("UserId", "BackgroundId") REFERENCES auth."AppearanceBackgrounds" ("UserId", "Id")
        );
        CREATE INDEX ON auth."AppearanceThemes" ("UserId", "BackgroundId") WHERE "BackgroundId" IS NOT NULL;

        ALTER TABLE auth."UserProfiles"
            ADD COLUMN "ActiveThemeId" uuid NULL,
            ADD COLUMN "AppearanceInitialized" boolean NOT NULL DEFAULT false,
            ADD CONSTRAINT "FK_UserProfiles_ActiveTheme" FOREIGN KEY ("UserId", "ActiveThemeId")
                REFERENCES auth."AppearanceThemes" ("UserId", "Id");

        WITH backgrounds AS (
            INSERT INTO auth."AppearanceBackgrounds" ("UserId", "Id", "Data")
            SELECT "UserId", gen_random_uuid(), "Background" FROM auth."UserProfiles" WHERE "Background" IS NOT NULL
            RETURNING "UserId", "Id"
        ), themes AS (
            INSERT INTO auth."AppearanceThemes" ("UserId", "Id", "Name", "Theme", "Background", "BackgroundId", "LegacyOrigin")
            SELECT p."UserId", gen_random_uuid(), 'Mi apariencia actual',
                COALESCE(NULLIF(p."Preferences" -> 'theme', 'null'::jsonb), '{}'::jsonb),
                COALESCE(NULLIF(p."Preferences" -> 'background', 'null'::jsonb), '{}'::jsonb), b."Id", true
            FROM auth."UserProfiles" p LEFT JOIN backgrounds b USING ("UserId")
            WHERE b."Id" IS NOT NULL OR p."Preferences" ?| ARRAY['theme', 'background']
            RETURNING "UserId", "Id"
        )
        UPDATE auth."UserProfiles" p SET "ActiveThemeId" = t."Id", "AppearanceInitialized" = true,
            "Revision" = p."Revision" + 1, "UpdatedAtUtc" = now()
        FROM themes t WHERE p."UserId" = t."UserId";
        """);

    protected override void Down(MigrationBuilder migrationBuilder) =>
        throw new NotSupportedException("Rolling back this migration would remove saved personal themes.");
}
