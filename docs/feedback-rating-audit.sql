-- Read-only audit. Export the rated rows before applying the migration for data rollback.
SELECT "UserId", "CourseId", COUNT(*) AS ratings FROM "CourseComments"
WHERE "ParentCommentId" IS NULL AND "Rating" IS NOT NULL AND "Status" <> -1
GROUP BY "UserId", "CourseId" HAVING COUNT(*) > 1;
SELECT "Id", "UserId", "CourseId", "Rating" FROM "CourseComments" WHERE "ParentCommentId" IS NOT NULL AND "Rating" IS NOT NULL;
SELECT "UserId", "ExamId", COUNT(*) AS ratings FROM "ExamComments"
WHERE "ParentCommentId" IS NULL AND "Rating" IS NOT NULL AND "Status" <> -1
GROUP BY "UserId", "ExamId" HAVING COUNT(*) > 1;
SELECT "Id", "UserId", "ExamId", "Rating" FROM "ExamComments" WHERE "ParentCommentId" IS NOT NULL AND "Rating" IS NOT NULL;

-- Export these result sets before migration; Down cannot restore normalized ratings.
SELECT "Id", "UserId", "CourseId", "ParentCommentId", "Rating", "Status", "CreatedAt" FROM "CourseComments" WHERE "Rating" IS NOT NULL ORDER BY "Id";
SELECT "Id", "UserId", "ExamId", "ParentCommentId", "Rating", "Status", "CreatedAt" FROM "ExamComments" WHERE "Rating" IS NOT NULL ORDER BY "Id";
