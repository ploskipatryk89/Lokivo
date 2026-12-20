using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lokivo.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class IdentityOrganizationGroups : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "AspNetUsers",
                type: "uniqueidentifier",
                nullable: true);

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

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_OrganizationId",
                table: "AspNetUsers",
                column: "OrganizationId");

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

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Organizations_OrganizationId",
                table: "AspNetUsers",
                column: "OrganizationId",
                principalTable: "Organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
            migrationBuilder.Sql("""
                IF EXISTS (SELECT UserId FROM OrganizationMemberships GROUP BY UserId HAVING COUNT(*) > 1)
                    THROW 50001, 'Konto należy do kilku organizacji. Migracja przerwana.', 1;
                IF EXISTS (SELECT 1 FROM OrganizationMemberships m LEFT JOIN AspNetUsers u ON u.Id=m.UserId
                           WHERE u.Id IS NULL OR m.IsActive=0 OR m.DeletedAt IS NOT NULL)
                    THROW 50002, 'Wykryto nieaktywne członkostwo lub brak konta.', 1;

                UPDATE AspNetRoles SET IsSystem=1;
                INSERT INTO AspNetRoles (Id, OrganizationId, Name, NormalizedName, DisplayName, IsAdministrator, IsSystem, ConcurrencyStamp)
                SELECT Id, OrganizationId, LOWER('group-'+CONVERT(varchar(36),Id)),
                       UPPER('group-'+CONVERT(varchar(36),Id)), Name, IsAdministrator, IsSystem, NEWID()
                FROM OrganizationRoles;

                UPDATE u SET OrganizationId=m.OrganizationId
                FROM AspNetUsers u JOIN OrganizationMemberships m ON m.UserId=u.Id;
                INSERT INTO AspNetUserRoles (UserId,RoleId) SELECT UserId,RoleId FROM OrganizationMemberships;
                INSERT INTO AspNetRoleClaims (RoleId,ClaimType,ClaimValue)
                SELECT RoleId,N'Permission',PermissionId FROM OrganizationRolePermissions;
                """);
            migrationBuilder.DropTable(
                name: "OrganizationMemberships");

            migrationBuilder.DropTable(
                name: "OrganizationRolePermissions");

            migrationBuilder.DropTable(
                name: "OrganizationRoles");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetRoles_Organizations_OrganizationId",
                table: "AspNetRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Organizations_OrganizationId",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_OrganizationId",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_AspNetRoles_OrganizationId_DisplayName",
                table: "AspNetRoles");

            migrationBuilder.CreateTable(
                name: "OrganizationRoles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsAdministrator = table.Column<bool>(type: "bit", nullable: false),
                    IsSystem = table.Column<bool>(type: "bit", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false)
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
                name: "OrganizationMemberships",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganizationMemberships", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrganizationMemberships_OrganizationRoles_OrganizationId_RoleId",
                        columns: x => new { x.OrganizationId, x.RoleId },
                        principalTable: "OrganizationRoles",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrganizationMemberships_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationMemberships_OrganizationId_RoleId",
                table: "OrganizationMemberships",
                columns: new[] { "OrganizationId", "RoleId" });

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationMemberships_UserId_OrganizationId",
                table: "OrganizationMemberships",
                columns: new[] { "UserId", "OrganizationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationRolePermissions_PermissionId",
                table: "OrganizationRolePermissions",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationRoles_OrganizationId_Name",
                table: "OrganizationRoles",
                columns: new[] { "OrganizationId", "Name" },
                unique: true);
            migrationBuilder.Sql("""
                INSERT INTO OrganizationRoles (Id,OrganizationId,Name,IsAdministrator,IsSystem)
                SELECT Id,OrganizationId,DisplayName,IsAdministrator,IsSystem FROM AspNetRoles WHERE OrganizationId IS NOT NULL;
                INSERT INTO OrganizationMemberships (Id,OrganizationId,RoleId,CreatedAt,IsActive,UserId)
                SELECT NEWID(),r.OrganizationId,r.Id,SYSUTCDATETIME(),1,u.Id
                FROM AspNetUserRoles l JOIN AspNetUsers u ON u.Id=l.UserId
                JOIN OrganizationRoles r ON r.Id=l.RoleId AND r.OrganizationId=u.OrganizationId;
                INSERT INTO OrganizationRolePermissions (RoleId,PermissionId)
                SELECT c.RoleId,c.ClaimValue FROM AspNetRoleClaims c JOIN OrganizationRoles r ON c.RoleId=r.Id
                WHERE c.ClaimType=N'Permission';
                DELETE FROM AspNetRoles WHERE OrganizationId IS NOT NULL;
                """);
            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "AspNetUsers");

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
    }
}

