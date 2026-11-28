using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace eCom.infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class categoryaddd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "Bags",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bags_CategoryId",
                table: "Bags",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bags_Categories_CategoryId",
                table: "Bags",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bags_Categories_CategoryId",
                table: "Bags");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropIndex(
                name: "IX_Bags_CategoryId",
                table: "Bags");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "Bags");
        }
    }
}
