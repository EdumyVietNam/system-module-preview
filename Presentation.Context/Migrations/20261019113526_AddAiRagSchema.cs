using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Pgvector;

#nullable disable

namespace Presentation.Context.Migrations
{
    /// <inheritdoc />
    public partial class AddAiRagSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "ai");

            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:vector", ",,");

            migrationBuilder.CreateTable(
                name: "course_indexes",
                schema: "ai",
                columns: table => new
                {
                    course_id = table.Column<int>(type: "integer", nullable: false),
                    generation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    source_fingerprint = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    embedding_model = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    embedding_digest = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    embedding_dimension = table.Column<int>(type: "integer", nullable: false, defaultValue: 768),
                    normalization_version = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    chunking_version = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    prefix_version = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_course_indexes", x => new { x.course_id, x.generation_id });
                    table.CheckConstraint("ck_course_indexes_active_ready", "NOT is_active OR status = 'ready'");
                    table.CheckConstraint("ck_course_indexes_course", "course_id > 0");
                    table.CheckConstraint("ck_course_indexes_dimension", "embedding_dimension = 768");
                    table.CheckConstraint("ck_course_indexes_status", "status IN ('building','ready','failed','interrupted')");
                });

            migrationBuilder.CreateTable(
                name: "chunks",
                schema: "ai",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    course_id = table.Column<int>(type: "integer", nullable: false),
                    generation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_type = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    source_id = table.Column<int>(type: "integer", nullable: false),
                    section_id = table.Column<int>(type: "integer", nullable: true),
                    lesson_id = table.Column<int>(type: "integer", nullable: true),
                    chunk_index = table.Column<int>(type: "integer", nullable: false),
                    course_title = table.Column<string>(type: "text", nullable: false),
                    section_title = table.Column<string>(type: "text", nullable: true),
                    lesson_title = table.Column<string>(type: "text", nullable: true),
                    heading = table.Column<string>(type: "text", nullable: true),
                    content = table.Column<string>(type: "text", nullable: false),
                    content_hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    embedding = table.Column<Vector>(type: "vector(768)", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_chunks", x => x.id);
                    table.CheckConstraint("ck_chunks_content", "length(btrim(content)) > 0");
                    table.CheckConstraint("ck_chunks_source", "source_id > 0 AND chunk_index >= 0");
                    table.CheckConstraint("ck_chunks_source_type", "source_type IN ('course_metadata','section_metadata','lesson_metadata','article')");
                    table.ForeignKey(
                        name: "FK_chunks_course_indexes_course_id_generation_id",
                        columns: x => new { x.course_id, x.generation_id },
                        principalSchema: "ai",
                        principalTable: "course_indexes",
                        principalColumns: new[] { "course_id", "generation_id" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "reindex_jobs",
                schema: "ai",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    course_id = table.Column<int>(type: "integer", nullable: false),
                    generation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    source_count = table.Column<int>(type: "integer", nullable: false),
                    chunk_count = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    started_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    finished_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    error_code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reindex_jobs", x => x.id);
                    table.CheckConstraint("ck_reindex_jobs_counts", "source_count >= 0 AND chunk_count >= 0");
                    table.CheckConstraint("ck_reindex_jobs_status", "status IN ('queued','running','completed','failed','interrupted')");
                    table.ForeignKey(
                        name: "FK_reindex_jobs_course_indexes_course_id_generation_id",
                        columns: x => new { x.course_id, x.generation_id },
                        principalSchema: "ai",
                        principalTable: "course_indexes",
                        principalColumns: new[] { "course_id", "generation_id" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_chunks_course_generation",
                schema: "ai",
                table: "chunks",
                columns: new[] { "course_id", "generation_id" });

            migrationBuilder.CreateIndex(
                name: "ux_chunks_source_position",
                schema: "ai",
                table: "chunks",
                columns: new[] { "course_id", "generation_id", "source_type", "source_id", "chunk_index" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_course_indexes_active_course",
                schema: "ai",
                table: "course_indexes",
                column: "course_id",
                unique: true,
                filter: "is_active");

            migrationBuilder.CreateIndex(
                name: "ix_reindex_jobs_course_generation",
                schema: "ai",
                table: "reindex_jobs",
                columns: new[] { "course_id", "generation_id" });

            migrationBuilder.CreateIndex(
                name: "ix_reindex_jobs_status_created",
                schema: "ai",
                table: "reindex_jobs",
                columns: new[] { "status", "created_at" });

            migrationBuilder.CreateIndex(
                name: "ux_reindex_jobs_in_progress",
                schema: "ai",
                table: "reindex_jobs",
                column: "course_id",
                unique: true,
                filter: "status IN ('queued','running')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "chunks",
                schema: "ai");

            migrationBuilder.DropTable(
                name: "reindex_jobs",
                schema: "ai");

            migrationBuilder.DropTable(
                name: "course_indexes",
                schema: "ai");

            // vector may be used by other schemas; rollback preserves the extension.
        }
    }
}
