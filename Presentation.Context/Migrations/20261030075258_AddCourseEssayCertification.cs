using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Presentation.Context.Migrations
{
    /// <inheritdoc />
    public partial class AddCourseEssayCertification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CourseEssayAssignments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CourseId = table.Column<int>(type: "integer", nullable: false),
                    PublicUrl = table.Column<string>(type: "varchar(1000)", nullable: false),
                    Code = table.Column<string>(type: "varchar(50)", nullable: true),
                    Name = table.Column<string>(type: "varchar(255)", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    IsDefault = table.Column<bool>(type: "boolean", nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "varchar(255)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseEssayAssignments", x => x.Id);
                    table.CheckConstraint("CK_CourseEssayAssignments_PublicUrl", "length(trim(\"PublicUrl\")) > 0");
                    table.ForeignKey(
                        name: "FK_CourseEssayAssignments_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CourseEssaySubmissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AssignmentId = table.Column<int>(type: "integer", nullable: false),
                    StudentId = table.Column<string>(type: "varchar(36)", nullable: false),
                    SubmissionUrl = table.Column<string>(type: "varchar(1000)", nullable: false),
                    GradingResult = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    Score = table.Column<decimal>(type: "numeric(4,2)", nullable: true),
                    GradedBy = table.Column<string>(type: "varchar(36)", nullable: true),
                    GradedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    GradingNote = table.Column<string>(type: "text", nullable: true),
                    Code = table.Column<string>(type: "varchar(50)", nullable: true),
                    Name = table.Column<string>(type: "varchar(255)", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    IsDefault = table.Column<bool>(type: "boolean", nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "varchar(255)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseEssaySubmissions", x => x.Id);
                    table.CheckConstraint("CK_CourseEssaySubmissions_Grading", "(\"GradingResult\" = 0 AND \"GradedBy\" IS NULL AND \"GradedAt\" IS NULL AND \"Score\" IS NULL) OR (\"GradingResult\" IN (1, 2) AND \"GradedBy\" IS NOT NULL AND \"GradedAt\" IS NOT NULL)");
                    table.CheckConstraint("CK_CourseEssaySubmissions_Score", "\"Score\" IS NULL OR (\"Score\" >= 0 AND \"Score\" <= 10)");
                    table.CheckConstraint("CK_CourseEssaySubmissions_Url", "length(trim(\"SubmissionUrl\")) > 0");
                    table.ForeignKey(
                        name: "FK_CourseEssaySubmissions_AspNetUsers_GradedBy",
                        column: x => x.GradedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CourseEssaySubmissions_AspNetUsers_StudentId",
                        column: x => x.StudentId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CourseEssaySubmissions_CourseEssayAssignments_AssignmentId",
                        column: x => x.AssignmentId,
                        principalTable: "CourseEssayAssignments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CourseEssayAssignments_CourseId",
                table: "CourseEssayAssignments",
                column: "CourseId",
                unique: true,
                filter: "\"Status\" <> -1");

            migrationBuilder.CreateIndex(
                name: "IX_CourseEssaySubmissions_AssignmentId_GradingResult",
                table: "CourseEssaySubmissions",
                columns: new[] { "AssignmentId", "GradingResult" });

            migrationBuilder.CreateIndex(
                name: "IX_CourseEssaySubmissions_AssignmentId_StudentId_CreatedAt",
                table: "CourseEssaySubmissions",
                columns: new[] { "AssignmentId", "StudentId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_CourseEssaySubmissions_GradedBy",
                table: "CourseEssaySubmissions",
                column: "GradedBy");

            migrationBuilder.CreateIndex(
                name: "IX_CourseEssaySubmissions_StudentId",
                table: "CourseEssaySubmissions",
                column: "StudentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CourseEssaySubmissions");

            migrationBuilder.DropTable(
                name: "CourseEssayAssignments");
        }
    }
}
