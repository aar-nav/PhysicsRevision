using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PhysicsRevision.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddQuestionDifficulty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Difficulty",
                table: "Questions",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Questions_TopicId_Difficulty",
                table: "Questions",
                columns: new[] { "TopicId", "Difficulty" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Questions_TopicId_Difficulty",
                table: "Questions");

            migrationBuilder.DropColumn(
                name: "Difficulty",
                table: "Questions");
        }
    }
}
