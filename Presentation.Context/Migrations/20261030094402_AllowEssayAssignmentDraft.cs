using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Presentation.Context.Migrations
{
    /// <inheritdoc />
    public partial class AllowEssayAssignmentDraft : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_CourseEssayAssignments_PublicUrl",
                table: "CourseEssayAssignments");

            migrationBuilder.AlterColumn<string>(
                name: "PublicUrl",
                table: "CourseEssayAssignments",
                type: "varchar(1000)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(1000)");

            migrationBuilder.AddColumn<string>(
                name: "StoragePath",
                table: "CourseEssayAssignments",
                type: "varchar(1000)",
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_CourseEssayAssignments_PublicUrl",
                table: "CourseEssayAssignments",
                sql: "\"PublicUrl\" IS NULL OR length(trim(\"PublicUrl\")) > 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_CourseEssayAssignments_PublicUrl",
                table: "CourseEssayAssignments");

            migrationBuilder.DropColumn(
                name: "StoragePath",
                table: "CourseEssayAssignments");

            migrationBuilder.AlterColumn<string>(
                name: "PublicUrl",
                table: "CourseEssayAssignments",
                type: "varchar(1000)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(1000)",
                oldNullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_CourseEssayAssignments_PublicUrl",
                table: "CourseEssayAssignments",
                sql: "length(trim(\"PublicUrl\")) > 0");
        }
    }
}
