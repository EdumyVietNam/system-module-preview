using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Presentation.Context.Migrations
{
    /// <inheritdoc />
    public partial class RefactorExamScoringToTenPointScale : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "QuestionsPerAttempt",
                table: "Exams",
                type: "integer",
                nullable: false,
                defaultValue: 10);

            migrationBuilder.AddColumn<decimal>(
                name: "PassingScoreSnapshot",
                table: "ExamAttempts",
                type: "numeric(18,2)",
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE "Exams" AS e
                SET "QuestionsPerAttempt" = counts."QuestionCount"
                FROM (
                    SELECT "ExamId", COUNT(*)::integer AS "QuestionCount"
                    FROM "ExamQuestions"
                    GROUP BY "ExamId"
                ) AS counts
                WHERE e."Id" = counts."ExamId"
                  AND counts."QuestionCount" > 0;
                """);

            migrationBuilder.Sql(
                """
                UPDATE "ExamAttempts" AS a
                SET "Score" = CASE
                    WHEN a."Score" IS NULL THEN NULL
                    WHEN e."TotalPoints" > 0
                        THEN ROUND(LEAST(10, GREATEST(0, a."Score" * 10 / e."TotalPoints"))::numeric, 2)
                    WHEN COALESCE(a."TotalQuestions", 0) > 0 AND a."TotalCorrect" IS NOT NULL
                        THEN ROUND(LEAST(10, GREATEST(0, a."TotalCorrect" * 10.0 / a."TotalQuestions"))::numeric, 2)
                    ELSE LEAST(10, GREATEST(0, a."Score"))
                END
                FROM "Exams" AS e
                WHERE a."ExamId" = e."Id";
                """);

            migrationBuilder.Sql(
                """
                UPDATE "Exams"
                SET "PassingScore" = CASE
                    WHEN "PassingScore" IS NULL THEN NULL
                    WHEN "TotalPoints" > 0
                        THEN ROUND(LEAST(10, GREATEST(0, "PassingScore" * 10 / "TotalPoints"))::numeric, 2)
                    ELSE LEAST(10, GREATEST(0, "PassingScore"))
                END;
                """);

            migrationBuilder.Sql(
                """
                UPDATE "ExamAttempts" AS a
                SET "PassingScoreSnapshot" = e."PassingScore"
                FROM "Exams" AS e
                WHERE a."ExamId" = e."Id";
                """);

            migrationBuilder.DropColumn(
                name: "Point",
                table: "Questions");

            migrationBuilder.DropColumn(
                name: "TotalPoints",
                table: "Exams");

            migrationBuilder.DropColumn(
                name: "Point",
                table: "ExamQuestions");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Exams_PassingScore_Range",
                table: "Exams",
                sql: "\"PassingScore\" IS NULL OR (\"PassingScore\" >= 0 AND \"PassingScore\" <= 10)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Exams_QuestionsPerAttempt_Positive",
                table: "Exams",
                sql: "\"QuestionsPerAttempt\" > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_ExamAttempts_PassingScoreSnapshot_Range",
                table: "ExamAttempts",
                sql: "\"PassingScoreSnapshot\" IS NULL OR (\"PassingScoreSnapshot\" >= 0 AND \"PassingScoreSnapshot\" <= 10)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_ExamAttempts_Score_Range",
                table: "ExamAttempts",
                sql: "\"Score\" IS NULL OR (\"Score\" >= 0 AND \"Score\" <= 10)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Exams_PassingScore_Range",
                table: "Exams");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Exams_QuestionsPerAttempt_Positive",
                table: "Exams");

            migrationBuilder.DropCheckConstraint(
                name: "CK_ExamAttempts_PassingScoreSnapshot_Range",
                table: "ExamAttempts");

            migrationBuilder.DropCheckConstraint(
                name: "CK_ExamAttempts_Score_Range",
                table: "ExamAttempts");

            migrationBuilder.AddColumn<decimal>(
                name: "Point",
                table: "Questions",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 1m);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalPoints",
                table: "Exams",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 10m);

            migrationBuilder.AddColumn<decimal>(
                name: "Point",
                table: "ExamQuestions",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 1m);

            migrationBuilder.DropColumn(
                name: "QuestionsPerAttempt",
                table: "Exams");

            migrationBuilder.DropColumn(
                name: "PassingScoreSnapshot",
                table: "ExamAttempts");
        }
    }
}
