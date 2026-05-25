using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RetailOrder.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1622483767028-3f66f32aef97?w=500");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1629203851122-3726ecdf080e?w=500");
        }
    }
}
