using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ChefaaApi.Migrations;

/// <inheritdoc />
public partial class _20261222151721_AddSuppliers : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "SupplierId",
            table: "Products",
            type: "integer",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "Suppliers",
            columns: table => new
            {
                SupplierId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Country = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Suppliers", x => x.SupplierId);
            });

        migrationBuilder.UpdateData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 1,
            column: "SupplierId",
            value: 1);

        migrationBuilder.UpdateData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 2,
            column: "SupplierId",
            value: 2);

        migrationBuilder.UpdateData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 3,
            column: "SupplierId",
            value: 3);

        migrationBuilder.UpdateData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 4,
            column: "SupplierId",
            value: 3);

        migrationBuilder.UpdateData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 5,
            column: "SupplierId",
            value: 4);

        migrationBuilder.UpdateData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 6,
            column: "SupplierId",
            value: 1);

        migrationBuilder.UpdateData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 7,
            column: "SupplierId",
            value: 5);

        migrationBuilder.UpdateData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 8,
            column: "SupplierId",
            value: 4);

        migrationBuilder.UpdateData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 9,
            column: "SupplierId",
            value: 5);

        migrationBuilder.UpdateData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 10,
            column: "SupplierId",
            value: 2);

        migrationBuilder.UpdateData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 11,
            column: "SupplierId",
            value: 1);

        migrationBuilder.UpdateData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 12,
            column: "SupplierId",
            value: 5);

        migrationBuilder.UpdateData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 13,
            column: "SupplierId",
            value: 3);

        migrationBuilder.UpdateData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 14,
            column: "SupplierId",
            value: 4);

        migrationBuilder.UpdateData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 15,
            column: "SupplierId",
            value: 2);

        migrationBuilder.UpdateData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 16,
            column: "SupplierId",
            value: 1);

        migrationBuilder.InsertData(
            table: "Suppliers",
            columns: new[] { "SupplierId", "Country", "Name" },
            values: new object[,]
            {
                { 1, "Egypt", "Ibnsina Pharma" },
                { 2, "Egypt", "United Company of Pharmacists" },
                { 3, "Egypt", "Pharma Overseas" },
                { 4, "Egypt", "Multipharma" },
                { 5, "Egypt", "Egyptian Pharmaceutical Trading Company" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Products_SupplierId",
            table: "Products",
            column: "SupplierId");

        migrationBuilder.CreateIndex(
            name: "IX_Suppliers_Name",
            table: "Suppliers",
            column: "Name",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_Products_Suppliers_SupplierId",
            table: "Products",
            column: "SupplierId",
            principalTable: "Suppliers",
            principalColumn: "SupplierId",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Products_Suppliers_SupplierId",
            table: "Products");

        migrationBuilder.DropTable(
            name: "Suppliers");

        migrationBuilder.DropIndex(
            name: "IX_Products_SupplierId",
            table: "Products");

        migrationBuilder.DropColumn(
            name: "SupplierId",
            table: "Products");
    }
}
