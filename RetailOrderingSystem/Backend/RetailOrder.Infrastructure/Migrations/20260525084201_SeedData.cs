using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RetailOrder.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Brands",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Our own brand", "InHouse" },
                    { 2, "Pepsi beverages", "PepsiCo" },
                    { 3, "Coke beverages", "Coca-Cola" }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Delicious pizzas", "Pizza" },
                    { 2, "Refreshing beverages", "Cold Drinks" },
                    { 3, "Fresh breads", "Breads" }
                });

            migrationBuilder.InsertData(
                table: "Packagings",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Box" },
                    { 2, "Bottle" },
                    { 3, "Can" },
                    { 4, "Paper Bag" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "BrandId", "CategoryId", "Description", "ImageUrl", "Name", "PackagingId", "Price", "StockQuantity" },
                values: new object[,]
                {
                    { 1, 1, 1, "Classic cheese pizza", "https://images.unsplash.com/photo-1574071318508-1cdbab80d002?w=500", "Margherita", 1, 9.99m, 100 },
                    { 2, 1, 1, "Loaded with veggies", "https://images.unsplash.com/photo-1604382355076-af4b0eb60143?w=500", "Veg Supreme", 1, 12.99m, 100 },
                    { 3, 1, 1, "Farm fresh pizza", "https://images.unsplash.com/photo-1513104890138-7c749659a591?w=500", "Farmhouse", 1, 14.99m, 100 },
                    { 4, 2, 2, "Chilled Pepsi", "https://images.unsplash.com/photo-1629203851122-3726ecdf080e?w=500", "Pepsi", 2, 1.99m, 200 },
                    { 5, 3, 2, "Chilled Coke", "https://images.unsplash.com/photo-1554866585-cd94860890b7?w=500", "Coke", 3, 1.99m, 200 },
                    { 6, 3, 2, "Lemon lime soda", "https://images.unsplash.com/photo-1625772299848-391b6a87d7b3?w=500", "Sprite", 3, 1.99m, 200 },
                    { 7, 1, 3, "Freshly baked garlic bread", "https://images.unsplash.com/photo-1573140247632-f8fd74997d5c?w=500", "Garlic Bread", 4, 4.99m, 50 },
                    { 8, 1, 3, "Bread stuffed with cheese", "https://images.unsplash.com/photo-1590924978713-35f939be834e?w=500", "Cheese Bread", 4, 5.99m, 50 },
                    { 9, 1, 3, "Healthy brown bread", "https://images.unsplash.com/photo-1509440159596-0249088772ff?w=500", "Brown Bread", 4, 3.99m, 50 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Packagings",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Packagings",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Packagings",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Packagings",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
