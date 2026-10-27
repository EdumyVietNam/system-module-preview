using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Presentation.Context.Migrations
{
    /// <inheritdoc />
    public partial class AddAiCourseReindexOutbox : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "course_reindex_outbox",
                schema: "ai",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    course_id = table.Column<int>(type: "integer", nullable: false),
                    reason = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    attempt_count = table.Column<int>(type: "integer", nullable: false),
                    next_attempt_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    lease_until = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    remote_job_id = table.Column<Guid>(type: "uuid", nullable: true),
                    remote_generation_id = table.Column<Guid>(type: "uuid", nullable: true),
                    last_error = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    started_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    completed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_course_reindex_outbox", x => x.id);
                    table.CheckConstraint("ck_course_reindex_outbox_attempts", "attempt_count >= 0");
                    table.CheckConstraint("ck_course_reindex_outbox_course", "course_id > 0");
                    table.CheckConstraint("ck_course_reindex_outbox_status", "status IN ('pending','processing','succeeded','failed')");
                });

            migrationBuilder.CreateIndex(
                name: "ix_course_reindex_outbox_claim",
                schema: "ai",
                table: "course_reindex_outbox",
                columns: new[] { "status", "next_attempt_at", "id" });

            migrationBuilder.CreateIndex(
                name: "ix_course_reindex_outbox_course_status",
                schema: "ai",
                table: "course_reindex_outbox",
                columns: new[] { "course_id", "status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "course_reindex_outbox",
                schema: "ai");
        }
    }
}
