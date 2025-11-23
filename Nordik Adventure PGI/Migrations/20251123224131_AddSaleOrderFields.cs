using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Nordik_Adventure_PGI.Migrations
{
    /// <inheritdoc />
    public partial class AddSaleOrderFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DeliveryDate",
                table: "Sales",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrderStatus",
                table: "Sales",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "Nouveau");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeliveryDate",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "OrderStatus",
                table: "Sales");
        }
    }
}
