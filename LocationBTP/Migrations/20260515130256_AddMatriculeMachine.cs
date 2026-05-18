using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LocationBTP.Migrations
{
    /// <inheritdoc />
    public partial class AddMatriculeMachine : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Matricule",
                table: "Machines",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Matricule",
                table: "Machines");
        }
    }
}
