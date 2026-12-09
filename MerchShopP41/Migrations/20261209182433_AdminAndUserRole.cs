using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MerchShopP41.Migrations
{
    /// <inheritdoc />
    public partial class AdminAndUserRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Додати ролі Admin та User до таблиці AspNetRoles через міграцію
            //migrationBuilder.InsertData(
            //    table: "AspNetRoles",
            //    columns: new[] { "Id", "Name", "NormalizedName", "ConcurrencyStamp" },
            //    values: new object[,]
            //    {
            //        { Guid.NewGuid().ToString(), "Admin", "ADMIN", Guid.NewGuid().ToString() },
            //        { Guid.NewGuid().ToString(), "User", "USER", Guid.NewGuid().ToString() }
            //    });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
