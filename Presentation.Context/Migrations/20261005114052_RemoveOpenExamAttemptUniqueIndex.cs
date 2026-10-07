using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Presentation.Context.Migrations
{
    /// <inheritdoc />
    public partial class RemoveOpenExamAttemptUniqueIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ExamAttempts_UserId_ExamId",
                table: "ExamAttempts");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ExamAttempts_UserId_ExamId",
                table: "ExamAttempts",
                columns: new[] { "UserId", "ExamId" },
                unique: true,
                filter: "\"SubmitAt\" IS NULL AND \"Status\" <> -1");
        }
    }
}
