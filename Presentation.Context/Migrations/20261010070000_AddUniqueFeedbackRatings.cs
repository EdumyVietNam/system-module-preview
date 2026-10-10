using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Presentation.Context.CoreDBModelContext;

namespace Presentation.Context.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261010070000_AddUniqueFeedbackRatings")]
public sealed partial class AddUniqueFeedbackRatings : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
UPDATE "CourseComments" SET "Rating" = NULL WHERE "ParentCommentId" IS NOT NULL AND "Rating" IS NOT NULL;
WITH ranked AS (
 SELECT "Id", ROW_NUMBER() OVER (PARTITION BY "UserId", "CourseId" ORDER BY "CreatedAt" DESC, "Id" DESC) AS rn
 FROM "CourseComments" WHERE "ParentCommentId" IS NULL AND "Rating" IS NOT NULL AND "Status" <> -1
)
UPDATE "CourseComments" SET "Rating" = NULL WHERE "Id" IN (SELECT "Id" FROM ranked WHERE rn > 1);
CREATE UNIQUE INDEX "UX_CourseComments_UserRating" ON "CourseComments" ("UserId", "CourseId")
 WHERE "ParentCommentId" IS NULL AND "Rating" IS NOT NULL AND "Status" <> -1;
UPDATE "ExamComments" SET "Rating" = NULL WHERE "ParentCommentId" IS NOT NULL AND "Rating" IS NOT NULL;
WITH ranked AS (
 SELECT "Id", ROW_NUMBER() OVER (PARTITION BY "UserId", "ExamId" ORDER BY "CreatedAt" DESC, "Id" DESC) AS rn
 FROM "ExamComments" WHERE "ParentCommentId" IS NULL AND "Rating" IS NOT NULL AND "Status" <> -1
)
UPDATE "ExamComments" SET "Rating" = NULL WHERE "Id" IN (SELECT "Id" FROM ranked WHERE rn > 1);
CREATE UNIQUE INDEX "UX_ExamComments_UserRating" ON "ExamComments" ("UserId", "ExamId")
 WHERE "ParentCommentId" IS NULL AND "Rating" IS NOT NULL AND "Status" <> -1;
""");
    // Rollback removes constraints; normalized historical ratings need the pre-migration backup to restore.
    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
DROP INDEX "UX_CourseComments_UserRating";
DROP INDEX "UX_ExamComments_UserRating";
""");
}
