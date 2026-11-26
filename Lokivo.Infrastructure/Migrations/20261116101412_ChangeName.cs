using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lokivo.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ChangeName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrganizationMembership_Organization_OrganizationId",
                table: "OrganizationMembership");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrganizationMembership",
                table: "OrganizationMembership");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Organization",
                table: "Organization");

            migrationBuilder.RenameTable(
                name: "OrganizationMembership",
                newName: "OrganizationMemberships");

            migrationBuilder.RenameTable(
                name: "Organization",
                newName: "Organizations");

            migrationBuilder.RenameIndex(
                name: "IX_OrganizationMembership_UserId_OrganizationId",
                table: "OrganizationMemberships",
                newName: "IX_OrganizationMemberships_UserId_OrganizationId");

            migrationBuilder.RenameIndex(
                name: "IX_OrganizationMembership_OrganizationId",
                table: "OrganizationMemberships",
                newName: "IX_OrganizationMemberships_OrganizationId");

            migrationBuilder.RenameIndex(
                name: "IX_Organization_TaxNumber",
                table: "Organizations",
                newName: "IX_Organizations_TaxNumber");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrganizationMemberships",
                table: "OrganizationMemberships",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Organizations",
                table: "Organizations",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrganizationMemberships_Organizations_OrganizationId",
                table: "OrganizationMemberships",
                column: "OrganizationId",
                principalTable: "Organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrganizationMemberships_Organizations_OrganizationId",
                table: "OrganizationMemberships");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Organizations",
                table: "Organizations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrganizationMemberships",
                table: "OrganizationMemberships");

            migrationBuilder.RenameTable(
                name: "Organizations",
                newName: "Organization");

            migrationBuilder.RenameTable(
                name: "OrganizationMemberships",
                newName: "OrganizationMembership");

            migrationBuilder.RenameIndex(
                name: "IX_Organizations_TaxNumber",
                table: "Organization",
                newName: "IX_Organization_TaxNumber");

            migrationBuilder.RenameIndex(
                name: "IX_OrganizationMemberships_UserId_OrganizationId",
                table: "OrganizationMembership",
                newName: "IX_OrganizationMembership_UserId_OrganizationId");

            migrationBuilder.RenameIndex(
                name: "IX_OrganizationMemberships_OrganizationId",
                table: "OrganizationMembership",
                newName: "IX_OrganizationMembership_OrganizationId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Organization",
                table: "Organization",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrganizationMembership",
                table: "OrganizationMembership",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrganizationMembership_Organization_OrganizationId",
                table: "OrganizationMembership",
                column: "OrganizationId",
                principalTable: "Organization",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
