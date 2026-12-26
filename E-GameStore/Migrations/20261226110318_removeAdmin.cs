using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_GameStore.Migrations
{
    /// <inheritdoc />
    public partial class removeAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "email", "hashedPassword", "isAdmin", "username" },
                values: new object[] { 1, "admin@example.com", "$2a$11$XpugpmCN8ps/NdVOSquAd.x1fiwUkfea6StbXY7f2ly8PLn2RRGte", true, "admin" });
        }
    }
}
