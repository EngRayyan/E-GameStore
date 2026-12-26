using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_GameStore.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAdminPass : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "hashedPassword",
                value: "$2a$11$XpugpmCN8ps/NdVOSquAd.x1fiwUkfea6StbXY7f2ly8PLn2RRGte");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "hashedPassword",
                value: "$2a$11$XWwj8tbRJ5THfatuWSihn.K77BKtiEfw/ttZWwwioRhtV3l.CaG7W");
        }
    }
}
