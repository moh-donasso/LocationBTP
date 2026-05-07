using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LocationBTP.Migrations
{
    /// <inheritdoc />
    public partial class AddTokenSuiviToReservation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TokenSuivi",
                table: "Reservations",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TokenSuivi",
                table: "Reservations");
        }
    }
}
