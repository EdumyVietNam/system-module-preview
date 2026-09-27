using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Presentation.Context.Migrations
{
    /// <inheritdoc />
    public partial class AddPaymentOrderItemSnapshots : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ItemsComplete",
                table: "PaymentOrders",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "PaymentOrderItems",
                columns: table => new
                {
                    PaymentOrderId = table.Column<int>(type: "integer", nullable: false),
                    ItemType = table.Column<int>(type: "integer", nullable: false),
                    ItemId = table.Column<int>(type: "integer", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentOrderItems", x => new { x.PaymentOrderId, x.ItemType, x.ItemId });
                    table.ForeignKey(
                        name: "FK_PaymentOrderItems_PaymentOrders_PaymentOrderId",
                        column: x => x.PaymentOrderId,
                        principalTable: "PaymentOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            // Legacy enrollment links are the only recoverable product data.
            // ItemsComplete stays false because earlier links may have been removed or reassigned.
            migrationBuilder.Sql(
                """
                INSERT INTO "PaymentOrderItems" ("PaymentOrderId", "ItemType", "ItemId", "Title")
                SELECT e."PaymentOrderId", 0, e."CourseId", c."Title"
                FROM "Enrollments" AS e
                JOIN "Courses" AS c ON c."Id" = e."CourseId"
                WHERE e."PaymentOrderId" IS NOT NULL
                ON CONFLICT DO NOTHING;

                INSERT INTO "PaymentOrderItems" ("PaymentOrderId", "ItemType", "ItemId", "Title")
                SELECT e."PaymentOrderId", 1, e."ExamId", x."Title"
                FROM "ExamEnrollments" AS e
                JOIN "Exams" AS x ON x."Id" = e."ExamId"
                WHERE e."PaymentOrderId" IS NOT NULL
                ON CONFLICT DO NOTHING;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PaymentOrderItems");

            migrationBuilder.DropColumn(
                name: "ItemsComplete",
                table: "PaymentOrders");
        }
    }
}
