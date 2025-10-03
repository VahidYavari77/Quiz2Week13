using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Quiz2Week13.Migrations
{
    /// <inheritdoc />
    public partial class init2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Card",
                keyColumn: "Id",
                keyValue: -2);

            migrationBuilder.DeleteData(
                table: "Card",
                keyColumn: "Id",
                keyValue: -1);

            migrationBuilder.InsertData(
                table: "Card",
                columns: new[] { "Id", "Balance", "CardNumber", "HolderName", "IsActive", "Password" },
                values: new object[,]
                {
                    { 1, 5000f, "1111222233334444", "Ali", true, "1234" },
                    { 2, 3000f, "5555666677778888", "Reza", true, "5678" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Card",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Card",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.InsertData(
                table: "Card",
                columns: new[] { "Id", "Balance", "CardNumber", "HolderName", "IsActive", "Password" },
                values: new object[,]
                {
                    { -2, 3000f, "5555666677778888", "Reza", true, "5678" },
                    { -1, 5000f, "1111222233334444", "Ali", true, "1234" }
                });
        }
    }
}
