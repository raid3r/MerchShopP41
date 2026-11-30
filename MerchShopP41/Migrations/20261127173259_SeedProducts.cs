using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MerchShopP41.Migrations
{
    /// <inheritdoc />
    public partial class SeedProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Name", "Price", "IsAvailable" },
                values: new object[,]
                {
                    { "T-Shirt", 19.99m, true },
                    { "Hoodie", 39.99m, true },
                    { "Cap", 14.99m, true },
                    { "Mug", 9.99m, false },
                    { "Sticker Pack", 4.99m, true }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Видалення даних, якщо потрібно
        }
    }
}
