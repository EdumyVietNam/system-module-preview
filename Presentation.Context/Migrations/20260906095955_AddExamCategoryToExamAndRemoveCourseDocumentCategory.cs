using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Presentation.Context.Migrations
{
    /// <inheritdoc />
    public partial class AddExamCategoryToExamAndRemoveCourseDocumentCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CAT_CourseCategories");

            migrationBuilder.DropTable(
                name: "CAT_DocumentCategories");

            migrationBuilder.AddColumn<int>(
                name: "ExamCategoryId",
                table: "Exams",
                type: "integer",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEIjMibZN/E8iSVJefARj2DVVDRCjausJUP1FO7MIKGFaOa1/8KDH2HJ+50pevEQgUQ==");

            migrationBuilder.CreateIndex(
                name: "IX_Exams_ExamCategoryId",
                table: "Exams",
                column: "ExamCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Exams_CAT_ExamCategories_ExamCategoryId",
                table: "Exams",
                column: "ExamCategoryId",
                principalTable: "CAT_ExamCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Exams_CAT_ExamCategories_ExamCategoryId",
                table: "Exams");

            migrationBuilder.DropIndex(
                name: "IX_Exams_ExamCategoryId",
                table: "Exams");

            migrationBuilder.DropColumn(
                name: "ExamCategoryId",
                table: "Exams");

            migrationBuilder.CreateTable(
                name: "CAT_CourseCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ParentId = table.Column<int>(type: "integer", nullable: true),
                    Code = table.Column<string>(type: "varchar(50)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "varchar(255)", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    IsDefault = table.Column<bool>(type: "boolean", nullable: true),
                    Name = table.Column<string>(type: "varchar(255)", nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CAT_CourseCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CAT_CourseCategories_CAT_CourseCategories_ParentId",
                        column: x => x.ParentId,
                        principalTable: "CAT_CourseCategories",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CAT_DocumentCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ParentId = table.Column<int>(type: "integer", nullable: true),
                    Code = table.Column<string>(type: "varchar(50)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "varchar(255)", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    IsDefault = table.Column<bool>(type: "boolean", nullable: true),
                    Name = table.Column<string>(type: "varchar(255)", nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CAT_DocumentCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CAT_DocumentCategories_CAT_DocumentCategories_ParentId",
                        column: x => x.ParentId,
                        principalTable: "CAT_DocumentCategories",
                        principalColumn: "Id");
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAECgtZO4+r5ku+2gPHu1bpyiOftZlDwa3vFr9JxiByCcvrAkvtHZRjCocU/+G8LCbPA==");

            migrationBuilder.CreateIndex(
                name: "IX_CAT_CourseCategories_Code",
                table: "CAT_CourseCategories",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CAT_CourseCategories_Name",
                table: "CAT_CourseCategories",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_CAT_CourseCategories_ParentId",
                table: "CAT_CourseCategories",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_CAT_CourseCategories_Status",
                table: "CAT_CourseCategories",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_CAT_DocumentCategories_Code",
                table: "CAT_DocumentCategories",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CAT_DocumentCategories_Name",
                table: "CAT_DocumentCategories",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_CAT_DocumentCategories_ParentId",
                table: "CAT_DocumentCategories",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_CAT_DocumentCategories_Status",
                table: "CAT_DocumentCategories",
                column: "Status");
        }
    }
}
