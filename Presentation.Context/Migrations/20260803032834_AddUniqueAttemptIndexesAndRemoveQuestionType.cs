using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Presentation.Context.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueAttemptIndexesAndRemoveQuestionType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DELETE a FROM AttemptQuestions a
                JOIN (SELECT AttemptId, QuestionId, MIN(Id) AS KeepId
                      FROM AttemptQuestions
                      GROUP BY AttemptId, QuestionId
                      HAVING COUNT(*) > 1) d
                  ON a.AttemptId = d.AttemptId AND a.QuestionId = d.QuestionId AND a.Id <> d.KeepId;");

            migrationBuilder.Sql(@"
                DELETE a FROM AttemptAnswers a
                JOIN (SELECT AttemptId, QuestionId, MIN(Id) AS KeepId
                      FROM AttemptAnswers
                      GROUP BY AttemptId, QuestionId
                      HAVING COUNT(*) > 1) d
                  ON a.AttemptId = d.AttemptId AND a.QuestionId = d.QuestionId AND a.Id <> d.KeepId;");

            migrationBuilder.DropColumn(
                name: "QuestionType",
                table: "Questions");

            migrationBuilder.CreateIndex(
                name: "IX_AttemptQuestions_AttemptId_QuestionId",
                table: "AttemptQuestions",
                columns: new[] { "AttemptId", "QuestionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AttemptAnswers_AttemptId_QuestionId",
                table: "AttemptAnswers",
                columns: new[] { "AttemptId", "QuestionId" },
                unique: true);

            migrationBuilder.DropIndex(
                name: "IX_AttemptQuestions_AttemptId",
                table: "AttemptQuestions");

            migrationBuilder.DropIndex(
                name: "IX_AttemptAnswers_AttemptId",
                table: "AttemptAnswers");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_AttemptQuestions_AttemptId",
                table: "AttemptQuestions",
                column: "AttemptId");

            migrationBuilder.CreateIndex(
                name: "IX_AttemptAnswers_AttemptId",
                table: "AttemptAnswers",
                column: "AttemptId");

            migrationBuilder.AddColumn<int>(
                name: "QuestionType",
                table: "Questions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.DropIndex(
                name: "IX_AttemptQuestions_AttemptId_QuestionId",
                table: "AttemptQuestions");

            migrationBuilder.DropIndex(
                name: "IX_AttemptAnswers_AttemptId_QuestionId",
                table: "AttemptAnswers");
        }
    }
}
