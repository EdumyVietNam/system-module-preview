using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Presentation.Context.CoreDBModelContext;

#nullable disable

namespace Presentation.Context.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20261102120000_AllowAiChatOutOfScope")]
    public partial class AllowAiChatOutOfScope : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "ALTER TABLE ai.chat_history DROP CONSTRAINT ck_chat_history_basis; " +
                "ALTER TABLE ai.chat_history ADD CONSTRAINT ck_chat_history_basis " +
                "CHECK (answer_basis IN ('course','model_knowledge','course_and_model_knowledge','out_of_scope'));");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "DO $$ BEGIN " +
                "IF EXISTS (SELECT 1 FROM ai.chat_history WHERE answer_basis='out_of_scope') THEN " +
                "RAISE EXCEPTION 'Cannot remove out_of_scope basis while chat history contains it'; " +
                "END IF; END $$; " +
                "ALTER TABLE ai.chat_history DROP CONSTRAINT ck_chat_history_basis; " +
                "ALTER TABLE ai.chat_history ADD CONSTRAINT ck_chat_history_basis " +
                "CHECK (answer_basis IN ('course','model_knowledge','course_and_model_knowledge'));");
        }
    }
}
