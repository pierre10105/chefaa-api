using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ChefaaApi.Migrations;

/// <inheritdoc />
public partial class _20261206192424_SeedData : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "Categories",
            columns: new[] { "CategoryId", "Description", "Name", "RequiresPrescription" },
            values: new object[,]
            {
                { 1, "Painkillers and fever reducers", "Pain Relief", false },
                { 2, "Daily vitamins and minerals", "Vitamins & Supplements", false },
                { 3, "Prescription-only antibiotics", "Antibiotics", true },
                { 4, "Moisturizers, ointments and sun protection", "Skin Care", false }
            });

        migrationBuilder.InsertData(
            table: "Products",
            columns: new[] { "ProductId", "ActiveIngredient", "CategoryId", "ImageUrl", "Name", "Price", "StockQuantity" },
            values: new object[,]
            {
                { 1, "Paracetamol", 1, "https://placehold.co/300x300?text=Panadol", "Panadol 500mg", 25m, 100 },
                { 2, "Ibuprofen", 1, "https://placehold.co/300x300?text=Brufen", "Brufen 400mg", 38.5m, 80 },
                { 3, "Diclofenac Potassium", 1, "https://placehold.co/300x300?text=Cataflam", "Cataflam 50mg", 45m, 60 },
                { 4, "Diclofenac Diethylamine", 1, "https://placehold.co/300x300?text=Voltaren", "Voltaren Emulgel", 85m, 40 },
                { 5, "Multivitamin", 2, "https://placehold.co/300x300?text=Centrum", "Centrum Adults", 220m, 50 },
                { 6, "Ascorbic Acid", 2, "https://placehold.co/300x300?text=Vitamin+C", "Vitamin C 1000mg", 60m, 120 },
                { 7, "Cholecalciferol", 2, "https://placehold.co/300x300?text=Vitamin+D3", "Vitamin D3 5000 IU", 95m, 70 },
                { 8, "Fish Oil", 2, "https://placehold.co/300x300?text=Omega-3", "Omega-3 Fish Oil", 180m, 45 },
                { 9, "Zinc Sulfate", 2, "https://placehold.co/300x300?text=Zinc", "Zinc 50mg", 70m, 90 },
                { 10, "Amoxicillin / Clavulanic Acid", 3, "https://placehold.co/300x300?text=Augmentin", "Augmentin 1g", 150m, 30 },
                { 11, "Azithromycin", 3, "https://placehold.co/300x300?text=Zithromax", "Zithromax 500mg", 130m, 25 },
                { 12, "Ciprofloxacin", 3, "https://placehold.co/300x300?text=Ciprofloxacin", "Ciprofloxacin 500mg", 90m, 35 },
                { 13, "Metronidazole", 3, "https://placehold.co/300x300?text=Flagyl", "Flagyl 500mg", 40m, 55 },
                { 14, "Glycerin", 4, "https://placehold.co/300x300?text=Cetaphil", "Cetaphil Moisturizing Cream", 250m, 40 },
                { 15, "Dexpanthenol", 4, "https://placehold.co/300x300?text=Bepanthen", "Bepanthen Ointment", 75m, 65 },
                { 16, "Zinc Oxide", 4, "https://placehold.co/300x300?text=Sunscreen", "Sunscreen SPF 50", 320m, 0 }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 5);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 6);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 7);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 8);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 9);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 10);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 11);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 12);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 13);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 14);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 15);

        migrationBuilder.DeleteData(
            table: "Products",
            keyColumn: "ProductId",
            keyValue: 16);

        migrationBuilder.DeleteData(
            table: "Categories",
            keyColumn: "CategoryId",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Categories",
            keyColumn: "CategoryId",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "Categories",
            keyColumn: "CategoryId",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "Categories",
            keyColumn: "CategoryId",
            keyValue: 4);
    }
}
