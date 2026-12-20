using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Lokivo.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixedIdentityRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (
                    SELECT 1 FROM AspNetUserRoles l
                    JOIN AspNetRoles r ON r.Id=l.RoleId
                    JOIN AspNetUsers u ON u.Id=l.UserId
                    WHERE r.OrganizationId IS NOT NULL AND
                        (u.OrganizationId IS NULL OR r.OrganizationId<>u.OrganizationId OR
                         (r.IsAdministrator=0 AND r.DisplayName NOT IN ('Employee','Maintenance','Tenant','PropertyOwner')))
                ) THROW 50001, 'Nie można automatycznie przypisać roli użytkownikowi.', 1;

                INSERT INTO AspNetRoles (Id,Name,NormalizedName,ConcurrencyStamp,IsAdministrator,IsSystem)
                SELECT NEWID(),v.Name,UPPER(v.Name),NEWID(),0,1
                FROM (VALUES ('SystemAdmin'),('OrganizationAdmin'),('Employee'),('Maintenance'),('Tenant'),('PropertyOwner')) v(Name)
                WHERE NOT EXISTS (SELECT 1 FROM AspNetRoles WHERE NormalizedName=UPPER(v.Name));

                INSERT INTO AspNetUserRoles (UserId,RoleId)
                SELECT l.UserId, fixedRole.Id FROM AspNetUserRoles l
                JOIN AspNetRoles oldRole ON oldRole.Id=l.RoleId
                JOIN AspNetRoles fixedRole ON fixedRole.Name =
                    CASE WHEN oldRole.IsAdministrator=1 THEN 'OrganizationAdmin' ELSE oldRole.DisplayName END
                WHERE oldRole.OrganizationId IS NOT NULL AND fixedRole.OrganizationId IS NULL;

                DELETE FROM AspNetRoles WHERE OrganizationId IS NOT NULL OR NormalizedName='USER';

                IF EXISTS (SELECT u.Id FROM AspNetUsers u LEFT JOIN AspNetUserRoles l ON u.Id=l.UserId
                           GROUP BY u.Id HAVING COUNT(l.RoleId)<>1)
                    THROW 50002, 'Każde konto musi mieć dokładnie jedną rolę.', 1;
                """);

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetRoles_Organizations_OrganizationId",
                table: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Permissions");

            migrationBuilder.DropIndex(
                name: "IX_AspNetRoles_OrganizationId_DisplayName",
                table: "AspNetRoles");

            migrationBuilder.DropColumn(
                name: "DisplayName",
                table: "AspNetRoles");

            migrationBuilder.DropColumn(
                name: "IsAdministrator",
                table: "AspNetRoles");

            migrationBuilder.DropColumn(
                name: "IsSystem",
                table: "AspNetRoles");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "AspNetRoles");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DisplayName",
                table: "AspNetRoles",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsAdministrator",
                table: "AspNetRoles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSystem",
                table: "AspNetRoles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "AspNetRoles",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Permissions",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Label = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissions", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "Label" },
                values: new object[,]
                {
                    { "PropertyOwners.Create", "Dodawanie klientów" },
                    { "PropertyOwners.Delete", "Usuwanie klientów" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoles_OrganizationId_DisplayName",
                table: "AspNetRoles",
                columns: new[] { "OrganizationId", "DisplayName" },
                unique: true,
                filter: "[OrganizationId] IS NOT NULL AND [DisplayName] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetRoles_Organizations_OrganizationId",
                table: "AspNetRoles",
                column: "OrganizationId",
                principalTable: "Organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            // Recreate the previous default groups. Custom grants cannot be inferred from fixed roles.
            migrationBuilder.Sql("""
                UPDATE AspNetRoles SET IsSystem=1 WHERE Name='SystemAdmin';
                INSERT INTO AspNetRoles (Id,Name,NormalizedName,ConcurrencyStamp,IsAdministrator,IsSystem)
                VALUES (NEWID(),'User','USER',NEWID(),0,1);

                INSERT INTO AspNetRoles (Id,OrganizationId,DisplayName,IsAdministrator,IsSystem,ConcurrencyStamp)
                SELECT NEWID(),o.Id,g.Label,g.AdminFlag,g.SystemFlag,NEWID()
                FROM Organizations o CROSS JOIN (VALUES
                    ('Administrator',1,1),('Employee',0,0),('Maintenance',0,0),
                    (N'Księgowość',0,0),('Tenant',0,1),('PropertyOwner',0,1)
                ) g(Label,AdminFlag,SystemFlag);
                UPDATE AspNetRoles SET Name=LOWER('group-'+CONVERT(varchar(36),Id)),
                    NormalizedName=UPPER('group-'+CONVERT(varchar(36),Id)) WHERE OrganizationId IS NOT NULL;

                INSERT INTO AspNetRoleClaims (RoleId,ClaimType,ClaimValue)
                SELECT Id,'Permission','PropertyOwners.Create' FROM AspNetRoles WHERE DisplayName='Employee';

                INSERT INTO AspNetUserRoles (UserId,RoleId)
                SELECT u.Id,g.Id FROM AspNetUsers u JOIN AspNetUserRoles l ON l.UserId=u.Id
                JOIN AspNetRoles r ON r.Id=l.RoleId
                JOIN AspNetRoles g ON g.OrganizationId=u.OrganizationId AND g.DisplayName=
                    CASE WHEN r.Name='OrganizationAdmin' THEN 'Administrator' ELSE r.Name END;
                INSERT INTO AspNetUserRoles (UserId,RoleId)
                SELECT u.Id,r.Id FROM AspNetUsers u CROSS JOIN AspNetRoles r
                WHERE u.OrganizationId IS NOT NULL AND r.Name='User';
                DELETE FROM AspNetRoles WHERE Name IN ('OrganizationAdmin','Employee','Tenant','PropertyOwner','Maintenance');
                """);
        }
    }
}

