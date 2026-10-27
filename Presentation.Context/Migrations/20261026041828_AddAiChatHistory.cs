using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Presentation.Context.Migrations
{
    /// <inheritdoc />
    public partial class AddAiChatHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "chat_sessions",
                schema: "ai",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    course_id = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_chat_sessions", x => x.id);
                    table.CheckConstraint("ck_chat_sessions_course", "course_id > 0");
                    table.CheckConstraint("ck_chat_sessions_user", "length(btrim(user_id)) > 0");
                });

            migrationBuilder.CreateTable(
                name: "chat_history",
                schema: "ai",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    session_id = table.Column<Guid>(type: "uuid", nullable: false),
                    question = table.Column<string>(type: "text", nullable: false),
                    answer = table.Column<string>(type: "text", nullable: false),
                    answer_basis = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    sources = table.Column<string>(type: "jsonb", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_chat_history", x => x.id);
                    table.CheckConstraint("ck_chat_history_answer", "length(btrim(answer)) > 0");
                    table.CheckConstraint("ck_chat_history_basis", "answer_basis IN ('course','model_knowledge','course_and_model_knowledge')");
                    table.CheckConstraint("ck_chat_history_question", "length(btrim(question)) > 0");
                    table.ForeignKey(
                        name: "FK_chat_history_chat_sessions_session_id",
                        column: x => x.session_id,
                        principalSchema: "ai",
                        principalTable: "chat_sessions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_chat_history_session_created",
                schema: "ai",
                table: "chat_history",
                columns: new[] { "session_id", "created_at", "id" });

            migrationBuilder.CreateIndex(
                name: "ux_chat_sessions_user_course",
                schema: "ai",
                table: "chat_sessions",
                columns: new[] { "user_id", "course_id" },
                unique: true);

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "chat_history",
                schema: "ai");

            migrationBuilder.DropTable(
                name: "chat_sessions",
                schema: "ai");

        }
    }
}
