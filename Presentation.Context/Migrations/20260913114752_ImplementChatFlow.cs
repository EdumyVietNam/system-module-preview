using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Presentation.Context.Migrations
{
    /// <inheritdoc />
    public partial class ImplementChatFlow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Conversations_Courses_CourseId",
                table: "Conversations");

            migrationBuilder.DropIndex(
                name: "IX_ChatMessages_ConversationId_CreatedAt",
                table: "ChatMessages");

            migrationBuilder.DropIndex(
                name: "IX_ChatMessages_SenderId",
                table: "ChatMessages");

            migrationBuilder.AddColumn<Guid>(
                name: "ClientMessageId",
                table: "ChatMessages",
                type: "uuid",
                nullable: false,
                defaultValueSql: "gen_random_uuid()");

            // Existing messages need distinct values before the unique sender/client index is created.
            // New values are supplied by the API, so the database default must not remain afterwards.
            migrationBuilder.Sql(
                "ALTER TABLE \"ChatMessages\" ALTER COLUMN \"ClientMessageId\" DROP DEFAULT;");

            migrationBuilder.AddColumn<DateTime>(
                name: "ReadAt",
                table: "ChatMessages",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessages_ConversationId_Id",
                table: "ChatMessages",
                columns: new[] { "ConversationId", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessages_SenderId_ClientMessageId",
                table: "ChatMessages",
                columns: new[] { "SenderId", "ClientMessageId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Conversations_Courses_CourseId",
                table: "Conversations",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Conversations_Courses_CourseId",
                table: "Conversations");

            migrationBuilder.DropIndex(
                name: "IX_ChatMessages_ConversationId_Id",
                table: "ChatMessages");

            migrationBuilder.DropIndex(
                name: "IX_ChatMessages_SenderId_ClientMessageId",
                table: "ChatMessages");

            migrationBuilder.DropColumn(
                name: "ClientMessageId",
                table: "ChatMessages");

            migrationBuilder.DropColumn(
                name: "ReadAt",
                table: "ChatMessages");

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessages_ConversationId_CreatedAt",
                table: "ChatMessages",
                columns: new[] { "ConversationId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessages_SenderId",
                table: "ChatMessages",
                column: "SenderId");

            migrationBuilder.AddForeignKey(
                name: "FK_Conversations_Courses_CourseId",
                table: "Conversations",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
