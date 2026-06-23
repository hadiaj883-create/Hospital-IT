using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalManagIT.Migrations
{
    /// <inheritdoc />
    public partial class AddComputerDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Cpu",
                table: "Computers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MacAddress",
                table: "Computers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Ram",
                table: "Computers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserName",
                table: "Computers",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Cpu",
                table: "Computers");

            migrationBuilder.DropColumn(
                name: "MacAddress",
                table: "Computers");

            migrationBuilder.DropColumn(
                name: "Ram",
                table: "Computers");

            migrationBuilder.DropColumn(
                name: "UserName",
                table: "Computers");
        }
    }
}
