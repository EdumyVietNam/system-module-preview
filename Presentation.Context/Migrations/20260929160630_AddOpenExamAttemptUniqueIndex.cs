using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Presentation.Context.Migrations
{
    /// <inheritdoc />
    public partial class AddOpenExamAttemptUniqueIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                LOCK TABLE "ExamAttempts" IN SHARE ROW EXCLUSIVE MODE;

                UPDATE "ExamAttempts" AS attempt
                SET "Status" = -1,
                    "UpdatedAt" = NOW()
                FROM (
                    SELECT "Id",
                           ROW_NUMBER() OVER (
                               PARTITION BY "UserId", "ExamId"
                               ORDER BY "StartAt" DESC, "Id" DESC
                           ) AS row_number
                    FROM "ExamAttempts"
                    WHERE "SubmitAt" IS NULL AND "Status" <> -1
                ) AS ranked
                WHERE attempt."Id" = ranked."Id"
                  AND ranked.row_number > 1;

                DO $$
                DECLARE existing_index record;
                BEGIN
                    SELECT table_class.relname AS table_name,
                           table_namespace.nspname AS table_schema,
                           index_info.indisunique AS is_unique,
                           index_info.indisvalid AS is_valid,
                           index_info.indnkeyatts AS key_count,
                           index_info.indnatts AS column_count,
                           first_key.attname AS first_column,
                           second_key.attname AS second_column,
                           regexp_replace(
                               lower(pg_get_expr(index_info.indpred, index_info.indrelid)),
                               '[[:space:]()]',
                               '',
                               'g'
                           ) AS predicate
                    INTO existing_index
                    FROM pg_class AS index_class
                    JOIN pg_namespace AS index_namespace
                      ON index_namespace.oid = index_class.relnamespace
                    LEFT JOIN pg_index AS index_info
                      ON index_info.indexrelid = index_class.oid
                    LEFT JOIN pg_class AS table_class
                      ON table_class.oid = index_info.indrelid
                    LEFT JOIN pg_namespace AS table_namespace
                      ON table_namespace.oid = table_class.relnamespace
                    LEFT JOIN pg_attribute AS first_key
                      ON first_key.attrelid = index_info.indrelid
                     AND first_key.attnum = index_info.indkey[0]
                    LEFT JOIN pg_attribute AS second_key
                      ON second_key.attrelid = index_info.indrelid
                     AND second_key.attnum = index_info.indkey[1]
                    WHERE index_namespace.nspname = current_schema()
                      AND index_class.relname = 'IX_ExamAttempts_UserId_ExamId';

                    IF FOUND THEN
                        IF existing_index.table_name IS DISTINCT FROM 'ExamAttempts'
                            OR existing_index.table_schema IS DISTINCT FROM current_schema()
                            OR existing_index.is_unique IS DISTINCT FROM TRUE
                            OR existing_index.is_valid IS DISTINCT FROM TRUE
                            OR existing_index.key_count IS DISTINCT FROM 2
                            OR existing_index.column_count IS DISTINCT FROM 2
                            OR existing_index.first_column IS DISTINCT FROM 'UserId'
                            OR existing_index.second_column IS DISTINCT FROM 'ExamId'
                            OR COALESCE(existing_index.predicate, '') NOT IN (
                                '"submitat"isnulland"status"<>''-1''::integer',
                                '"submitat"isnulland"status"<>''-1''::int4',
                                '"submitat"isnulland"status"<>-1'
                            )
                        THEN
                            RAISE EXCEPTION 'Existing IX_ExamAttempts_UserId_ExamId has a different definition';
                        END IF;
                    END IF;
                END $$;

                CREATE UNIQUE INDEX IF NOT EXISTS "IX_ExamAttempts_UserId_ExamId"
                    ON "ExamAttempts" ("UserId", "ExamId")
                    WHERE "SubmitAt" IS NULL AND "Status" <> -1;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP INDEX IF EXISTS \"IX_ExamAttempts_UserId_ExamId\";");
        }
    }
}
