using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Lokivo.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class OrganizationRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_OrganizationMemberships_OrganizationId",
                table: "OrganizationMemberships");

            migrationBuilder.AddColumn<Guid>(
                name: "RoleId",
                table: "OrganizationMemberships",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "OrganizationRoles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    IsAdministrator = table.Column<bool>(type: "bit", nullable: false),
                    IsSystem = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganizationRoles", x => x.Id);
                    table.UniqueConstraint("AK_OrganizationRoles_OrganizationId_Id", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_OrganizationRoles_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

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

            migrationBuilder.CreateTable(
                name: "OrganizationRolePermissions",
                columns: table => new
                {
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PermissionId = table.Column<string>(type: "nvarchar(100)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganizationRolePermissions", x => new { x.RoleId, x.PermissionId });
                    table.ForeignKey(
                        name: "FK_OrganizationRolePermissions_OrganizationRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "OrganizationRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrganizationRolePermissions_Permissions_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "Label" },
                values: new object[,]
                {
                    { "PropertyOwners.Create", "Dodawanie klientów" },
                    { "PropertyOwners.Delete", "Usuwanie klientów" }
                });

            migrationBuilder.Sql("""
                INSERT INTO OrganizationRoles (Id, OrganizationId, Name, IsAdministrator, IsSystem)
                SELECT NEWID(), o.Id, r.Name, r.IsAdministrator, r.IsSystem
                FROM Organizations o CROSS JOIN (VALUES
                    (N'Administrator',1,1),(N'Employee',0,0),(N'Maintenance',0,0),
                    (N'Księgowość',0,0),(N'Tenant',0,1),(N'PropertyOwner',0,1)
                ) r(Name, IsAdministrator, IsSystem);

                INSERT INTO OrganizationRolePermissions (RoleId, PermissionId)
                SELECT Id, 'PropertyOwners.Create' FROM OrganizationRoles WHERE Name = 'Employee';

                UPDATE m SET RoleId = r.Id FROM OrganizationMemberships m
                JOIN OrganizationRoles r ON r.OrganizationId = m.OrganizationId AND r.Name = m.Role;
                IF EXISTS (SELECT 1 FROM OrganizationMemberships WHERE RoleId = '00000000-0000-0000-0000-000000000000')
                    THROW 50001, 'Nieznana rola organizacji', 1;
                """);
            migrationBuilder.DropColumn(
                name: "Role",
                table: "OrganizationMemberships");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationMemberships_OrganizationId_RoleId",
                table: "OrganizationMemberships",
                columns: new[] { "OrganizationId", "RoleId" });

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationRolePermissions_PermissionId",
                table: "OrganizationRolePermissions",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationRoles_OrganizationId_Name",
                table: "OrganizationRoles",
                columns: new[] { "OrganizationId", "Name" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_OrganizationMemberships_OrganizationRoles_OrganizationId_RoleId",
                table: "OrganizationMemberships",
                columns: new[] { "OrganizationId", "RoleId" },
                principalTable: "OrganizationRoles",
                principalColumns: new[] { "OrganizationId", "Id" },
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrganizationMemberships_OrganizationRoles_OrganizationId_RoleId",
                table: "OrganizationMemberships");

            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "OrganizationMemberships",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM OrganizationMemberships m JOIN OrganizationRoles r ON r.Id=m.RoleId
                    WHERE r.Name NOT IN ('Administrator','Tenant','Employee','Maintenance','PropertyOwner'))
                    THROW 50002, 'Przed wycofaniem migracji przypisz użytkownikom standardowe role', 1;
                UPDATE m SET Role = r.Name FROM OrganizationMemberships m JOIN OrganizationRoles r ON r.Id=m.RoleId;
                """);
            migrationBuilder.DropTable(
                name: "OrganizationRolePermissions");

            migrationBuilder.DropTable(
                name: "OrganizationRoles");

            migrationBuilder.DropTable(
                name: "Permissions");

            migrationBuilder.DropIndex(
                name: "IX_OrganizationMemberships_OrganizationId_RoleId",
                table: "OrganizationMemberships");

            migrationBuilder.DropColumn(
                name: "RoleId",
                table: "OrganizationMemberships");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationMemberships_OrganizationId",
                table: "OrganizationMemberships",
                column: "OrganizationId");
        }
    }
}

