using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PebbleQuizGarden.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Questions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Language = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Topic = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Level = table.Column<int>(type: "int", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Picture = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Answer = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Wrong1 = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Wrong2 = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Wrong3 = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Fact = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questions", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Questions_Language_Topic_Level",
                table: "Questions",
                columns: new[] { "Language", "Topic", "Level" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Questions");
        }
    }
}
