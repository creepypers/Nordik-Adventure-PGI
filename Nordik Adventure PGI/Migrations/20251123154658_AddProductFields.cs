using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Nordik_Adventure_PGI.Migrations
{
    /// <inheritdoc />
    public partial class AddProductFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DeliveryLeadTimeDays",
                table: "Products",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SafetyStock",
                table: "Products",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "StockEntryDate",
                table: "Products",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SupplierCode",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "SupplierDiscount",
                table: "Products",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "WarehouseLocation",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<double>(
                name: "WeightKg",
                table: "Products",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeliveryLeadTimeDays",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "SafetyStock",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "StockEntryDate",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "SupplierCode",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "SupplierDiscount",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "WarehouseLocation",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "WeightKg",
                table: "Products");
        }
    }
}
