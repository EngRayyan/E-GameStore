using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_GameStore.Migrations
{
    /// <inheritdoc />
    public partial class addCategoryId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "categoryId",
                table: "Games",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Games_categoryId",
                table: "Games",
                column: "categoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Games_LookUps_categoryId",
                table: "Games",
                column: "categoryId",
                principalTable: "LookUps",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Games_LookUps_categoryId",
                table: "Games");

            migrationBuilder.DropIndex(
                name: "IX_Games_categoryId",
                table: "Games");

            migrationBuilder.DropColumn(
                name: "categoryId",
                table: "Games");
        }
    }
}
