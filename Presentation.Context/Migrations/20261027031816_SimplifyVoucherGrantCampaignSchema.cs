using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Presentation.Context.Migrations
{
    /// <inheritdoc />
    public partial class SimplifyVoucherGrantCampaignSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserVouchers_VoucherGrantRuns_GrantRunId",
                table: "UserVouchers");

            migrationBuilder.DropTable(
                name: "VoucherAdminAudits");

            migrationBuilder.DropTable(
                name: "VoucherGrantRecipients");

            migrationBuilder.DropTable(
                name: "VoucherGrantRuns");

            migrationBuilder.DropIndex(
                name: "IX_UserVouchers_GrantRunId",
                table: "UserVouchers");

            migrationBuilder.DropColumn(
                name: "GrantRunId",
                table: "UserVouchers");

            migrationBuilder.AddColumn<int>(
                name: "GrantCampaignId",
                table: "UserVouchers",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserVouchers_GrantCampaignId",
                table: "UserVouchers",
                column: "GrantCampaignId");

            migrationBuilder.AddColumn<int>(
                name: "BusinessStatus",
                table: "VoucherGrantCampaigns",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "VoucherGrantCampaignResults",
                columns: table => new
                {
                    CampaignId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<string>(type: "varchar(36)", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    ReasonCode = table.Column<string>(type: "varchar(100)", nullable: true),
                    ProcessedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    GrantedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VoucherGrantCampaignResults", x => new { x.CampaignId, x.UserId });
                    table.ForeignKey(
                        name: "FK_VoucherGrantCampaignResults_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VoucherGrantCampaignResults_VoucherGrantCampaigns_CampaignId",
                        column: x => x.CampaignId,
                        principalTable: "VoucherGrantCampaigns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VoucherGrantCampaigns_BusinessStatus",
                table: "VoucherGrantCampaigns",
                column: "BusinessStatus");

            migrationBuilder.CreateIndex(
                name: "IX_VoucherGrantCampaignResults_Status_CampaignId",
                table: "VoucherGrantCampaignResults",
                columns: new[] { "Status", "CampaignId" });

            migrationBuilder.CreateIndex(
                name: "IX_VoucherGrantCampaignResults_UserId",
                table: "VoucherGrantCampaignResults",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserVouchers_VoucherGrantCampaigns_GrantCampaignId",
                table: "UserVouchers",
                column: "GrantCampaignId",
                principalTable: "VoucherGrantCampaigns",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserVouchers_VoucherGrantCampaigns_GrantCampaignId",
                table: "UserVouchers");

            migrationBuilder.DropTable(
                name: "VoucherGrantCampaignResults");

            migrationBuilder.DropIndex(
                name: "IX_VoucherGrantCampaigns_BusinessStatus",
                table: "VoucherGrantCampaigns");

            migrationBuilder.DropColumn(
                name: "BusinessStatus",
                table: "VoucherGrantCampaigns");

            migrationBuilder.DropIndex(
                name: "IX_UserVouchers_GrantCampaignId",
                table: "UserVouchers");

            migrationBuilder.DropColumn(
                name: "GrantCampaignId",
                table: "UserVouchers");

            migrationBuilder.AddColumn<int>(
                name: "GrantRunId",
                table: "UserVouchers",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "VoucherAdminAudits",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Action = table.Column<string>(type: "varchar(100)", nullable: false),
                    ActorUserId = table.Column<string>(type: "varchar(36)", nullable: false),
                    ChangesJson = table.Column<string>(type: "jsonb", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EntityId = table.Column<int>(type: "integer", nullable: true),
                    EntityType = table.Column<string>(type: "varchar(100)", nullable: false),
                    Reason = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VoucherAdminAudits", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VoucherGrantRuns",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CampaignId = table.Column<int>(type: "integer", nullable: false),
                    AlreadyGrantedCount = table.Column<int>(type: "integer", nullable: false),
                    CancellationRequestedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FailedCount = table.Column<int>(type: "integer", nullable: false),
                    FinishedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    GrantedCount = table.Column<int>(type: "integer", nullable: false),
                    LastError = table.Column<string>(type: "text", nullable: true),
                    LeaseToken = table.Column<Guid>(type: "uuid", nullable: true),
                    LeaseUntil = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RequestFingerprint = table.Column<string>(type: "varchar(128)", nullable: false),
                    RequestId = table.Column<Guid>(type: "uuid", nullable: false),
                    RequestedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    RequestedBy = table.Column<string>(type: "varchar(36)", nullable: false),
                    RulesSnapshot = table.Column<string>(type: "jsonb", nullable: false),
                    RulesVersion = table.Column<int>(type: "integer", nullable: false),
                    SkippedCount = table.Column<int>(type: "integer", nullable: false),
                    SnapshotAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    StartedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    TotalRecipients = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VoucherGrantRuns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VoucherGrantRuns_VoucherGrantCampaigns_CampaignId",
                        column: x => x.CampaignId,
                        principalTable: "VoucherGrantCampaigns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VoucherGrantRecipients",
                columns: table => new
                {
                    RunId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<string>(type: "varchar(36)", nullable: false),
                    AttemptCount = table.Column<int>(type: "integer", nullable: false),
                    CertificateCount = table.Column<int>(type: "integer", nullable: false),
                    EnrolledCourses = table.Column<int>(type: "integer", nullable: false),
                    EnrolledExams = table.Column<int>(type: "integer", nullable: false),
                    EnrolledProductsTotal = table.Column<int>(type: "integer", nullable: false),
                    GrantedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    NextAttemptAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PaidAmount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    PublishedCourses = table.Column<int>(type: "integer", nullable: false),
                    PublishedExams = table.Column<int>(type: "integer", nullable: false),
                    PublishedProductsTotal = table.Column<int>(type: "integer", nullable: false),
                    ReasonCode = table.Column<string>(type: "varchar(100)", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VoucherGrantRecipients", x => new { x.RunId, x.UserId });
                    table.ForeignKey(
                        name: "FK_VoucherGrantRecipients_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VoucherGrantRecipients_VoucherGrantRuns_RunId",
                        column: x => x.RunId,
                        principalTable: "VoucherGrantRuns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VoucherAdminAudits_ActorUserId_CreatedAt",
                table: "VoucherAdminAudits",
                columns: new[] { "ActorUserId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_VoucherAdminAudits_EntityType_EntityId_CreatedAt",
                table: "VoucherAdminAudits",
                columns: new[] { "EntityType", "EntityId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_VoucherGrantRecipients_Status_NextAttemptAt_RunId",
                table: "VoucherGrantRecipients",
                columns: new[] { "Status", "NextAttemptAt", "RunId" });

            migrationBuilder.CreateIndex(
                name: "IX_VoucherGrantRecipients_UserId",
                table: "VoucherGrantRecipients",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_VoucherGrantRuns_CampaignId_RequestId",
                table: "VoucherGrantRuns",
                columns: new[] { "CampaignId", "RequestId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VoucherGrantRuns_Status_LeaseUntil_Id",
                table: "VoucherGrantRuns",
                columns: new[] { "Status", "LeaseUntil", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_UserVouchers_GrantRunId",
                table: "UserVouchers",
                column: "GrantRunId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserVouchers_VoucherGrantRuns_GrantRunId",
                table: "UserVouchers",
                column: "GrantRunId",
                principalTable: "VoucherGrantRuns",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
