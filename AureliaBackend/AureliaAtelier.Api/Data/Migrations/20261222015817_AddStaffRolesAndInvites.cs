using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AureliaAtelier.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddStaffRolesAndInvites : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "InviteExpiresAt",
                table: "AdminUsers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InviteTokenHash",
                table: "AdminUsers",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SecurityStamp",
                table: "AdminUsers",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_AdminUsers_InviteTokenHash",
                table: "AdminUsers",
                column: "InviteTokenHash",
                unique: true,
                filter: "[InviteTokenHash] IS NOT NULL");

            // The single "Admin" role is split into Owner, ProductManager and Marketing. Existing admins keep full access.
            migrationBuilder.Sql("UPDATE [AdminUsers] SET [Role] = N'Owner' WHERE [Role] = N'Admin'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE [AdminUsers] SET [Role] = N'Admin' WHERE [Role] = N'Owner'");

            migrationBuilder.DropIndex(
                name: "IX_AdminUsers_InviteTokenHash",
                table: "AdminUsers");

            migrationBuilder.DropColumn(
                name: "InviteExpiresAt",
                table: "AdminUsers");

            migrationBuilder.DropColumn(
                name: "InviteTokenHash",
                table: "AdminUsers");

            migrationBuilder.DropColumn(
                name: "SecurityStamp",
                table: "AdminUsers");
        }
    }
}
