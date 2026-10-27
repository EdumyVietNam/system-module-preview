using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Presentation.Context.Migrations
{
    /// <inheritdoc />
    public partial class RefactorVoucherGrantRules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Rules",
                table: "VoucherGrantCampaigns");

            migrationBuilder.DropColumn(
                name: "RulesVersion",
                table: "VoucherGrantCampaigns");

            migrationBuilder.CreateTable(
                name: "VoucherGrantRules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CampaignId = table.Column<int>(type: "integer", nullable: false),
                    RulesVersion = table.Column<int>(type: "integer", nullable: false),
                    RegisteredFromUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RegisteredToUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EnrolledCourses_Min = table.Column<int>(type: "integer", nullable: true),
                    EnrolledCourses_Max = table.Column<int>(type: "integer", nullable: true),
                    EnrolledExams_Min = table.Column<int>(type: "integer", nullable: true),
                    EnrolledExams_Max = table.Column<int>(type: "integer", nullable: true),
                    EnrolledProductsTotal_Min = table.Column<int>(type: "integer", nullable: true),
                    EnrolledProductsTotal_Max = table.Column<int>(type: "integer", nullable: true),
                    CertificateCount_Min = table.Column<int>(type: "integer", nullable: true),
                    CertificateCount_Max = table.Column<int>(type: "integer", nullable: true),
                    PaidAmount_Min = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    PaidAmount_Max = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    PaidAmount_PaidFromUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PaidAmount_PaidToUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PublishedCourses_Min = table.Column<int>(type: "integer", nullable: true),
                    PublishedCourses_Max = table.Column<int>(type: "integer", nullable: true),
                    PublishedExams_Min = table.Column<int>(type: "integer", nullable: true),
                    PublishedExams_Max = table.Column<int>(type: "integer", nullable: true),
                    PublishedProductsTotal_Min = table.Column<int>(type: "integer", nullable: true),
                    PublishedProductsTotal_Max = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("PK_VoucherGrantRules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VoucherGrantRules_VoucherGrantCampaigns_CampaignId",
                        column: x => x.CampaignId,
                        principalTable: "VoucherGrantCampaigns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VoucherGrantRules_CampaignId",
                table: "VoucherGrantRules",
                column: "CampaignId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VoucherGrantRules_Status",
                table: "VoucherGrantRules",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VoucherGrantRules");

            migrationBuilder.AddColumn<string>(
                name: "Rules",
                table: "VoucherGrantCampaigns",
                type: "jsonb",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "RulesVersion",
                table: "VoucherGrantCampaigns",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
