using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_GameStore.Migrations
{
    /// <inheritdoc />
    public partial class updateAdminPassword : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "hashedPassword",
                value: "$2a$11$Uvif9QD.7uoTY3Grh30DG.EqWsfCXhW0sLgB5hfXNMEWeqwV.L43O");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "hashedPassword",
                value: "$2a$11$XpugpmCN8ps/NdVOSquAd.x1fiwUkfea6StbXY7f2ly8PLn2RRGte");
        }
    }
}
