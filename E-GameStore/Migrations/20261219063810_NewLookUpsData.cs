using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace E_GameStore.Migrations
{
    /// <inheritdoc />
    public partial class NewLookUpsData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "LookUps",
                columns: new[] { "Id", "majorId", "minorId", "name" },
                values: new object[,]
                {
                    { 1, 0, 1, "Catagory" },
                    { 2, 0, 2, "RPG" },
                    { 3, 0, 3, "Story mode" },
                    { 4, 0, 4, "Online mode" },
                    { 5, 0, 5, "Racing" },
                    { 6, 0, 6, "Sport" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "LookUps",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "LookUps",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "LookUps",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "LookUps",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "LookUps",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "LookUps",
                keyColumn: "Id",
                keyValue: 6);
        }
    }
}
