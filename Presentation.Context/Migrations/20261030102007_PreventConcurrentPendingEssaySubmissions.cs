using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Presentation.Context.Migrations
{
    /// <inheritdoc />
    public partial class PreventConcurrentPendingEssaySubmissions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "UX_CourseEssaySubmissions_OnePending",
                table: "CourseEssaySubmissions",
                columns: new[] { "AssignmentId", "StudentId" },
                unique: true,
                filter: "\"GradingResult\" = 0 AND \"Status\" <> -1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UX_CourseEssaySubmissions_OnePending",
                table: "CourseEssaySubmissions");
        }
    }
}
