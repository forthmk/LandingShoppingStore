using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AureliaAtelier.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenamePaidOrdersToPending : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Data only: every order used to be saved as "Paid". Orders now start as Pending.
            migrationBuilder.Sql("UPDATE [Orders] SET [Status] = N'Pending' WHERE [Status] = N'Paid';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE [Orders] SET [Status] = N'Paid' WHERE [Status] IN (N'Pending', N'For Delivery');");
        }
    }
}
