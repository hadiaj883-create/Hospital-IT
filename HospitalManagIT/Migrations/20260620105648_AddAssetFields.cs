using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalManagIT.Migrations
{
    /// <inheritdoc />
    public partial class AddAssetFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "Computers",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PurchaseDate",
                table: "Computers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SerialNumber",
                table: "Computers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Vendor",
                table: "Computers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "WarrantyExpireDate",
                table: "Computers",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Price",
                table: "Computers");

            migrationBuilder.DropColumn(
                name: "PurchaseDate",
                table: "Computers");

            migrationBuilder.DropColumn(
                name: "SerialNumber",
                table: "Computers");

            migrationBuilder.DropColumn(
                name: "Vendor",
                table: "Computers");

            migrationBuilder.DropColumn(
                name: "WarrantyExpireDate",
                table: "Computers");
        }
    }
}
