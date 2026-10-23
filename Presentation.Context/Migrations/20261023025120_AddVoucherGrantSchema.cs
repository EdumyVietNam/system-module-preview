using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Presentation.Context.Migrations
{
    /// <inheritdoc />
    public partial class AddVoucherGrantSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserVouchers_Vouchers_VoucherId",
                table: "UserVouchers");

            migrationBuilder.AddColumn<decimal>(
                name: "MaxDiscountAmount",
                table: "Vouchers",
                type: "numeric(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MinOrderAmount",
                table: "Vouchers",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "ReservedUsage",
                table: "Vouchers",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "GrantRunId",
                table: "UserVouchers",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GrantSource",
                table: "UserVouchers",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "GrantedBy",
                table: "UserVouchers",
                type: "varchar(36)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RevokeReason",
                table: "UserVouchers",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RevokedAt",
                table: "UserVouchers",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RevokedBy",
                table: "UserVouchers",
                type: "varchar(36)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestFingerprint",
                table: "PaymentOrders",
                type: "varchar(128)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RequestId",
                table: "PaymentOrders",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatorIdSnapshot",
                table: "PaymentOrderItems",
                type: "varchar(36)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DiscountAmount",
                table: "PaymentOrderItems",
                type: "numeric(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "NetAmount",
                table: "PaymentOrderItems",
                type: "numeric(18,2)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "VoucherAdminAudits",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ActorUserId = table.Column<string>(type: "varchar(36)", nullable: false),
                    Action = table.Column<string>(type: "varchar(100)", nullable: false),
                    EntityType = table.Column<string>(type: "varchar(100)", nullable: false),
                    EntityId = table.Column<int>(type: "integer", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Reason = table.Column<string>(type: "text", nullable: true),
                    ChangesJson = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VoucherAdminAudits", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VoucherGrantCampaigns",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    VoucherId = table.Column<int>(type: "integer", nullable: false),
                    RulesVersion = table.Column<int>(type: "integer", nullable: false),
                    Rules = table.Column<string>(type: "jsonb", nullable: false),
                    UpdatedBy = table.Column<string>(type: "varchar(36)", nullable: true),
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
                    table.PrimaryKey("PK_VoucherGrantCampaigns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VoucherGrantCampaigns_Vouchers_VoucherId",
                        column: x => x.VoucherId,
                        principalTable: "Vouchers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VoucherUsages",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "varchar(36)", nullable: false),
                    VoucherId = table.Column<int>(type: "integer", nullable: false),
                    PaymentOrderId = table.Column<int>(type: "integer", nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    ReservedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ReservedUntil = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ConsumedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ReleasedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ReleaseReason = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VoucherUsages", x => x.Id);
                    table.CheckConstraint("CK_VoucherUsages_DiscountAmount_NonNegative", "\"DiscountAmount\" >= 0");
                    table.ForeignKey(
                        name: "FK_VoucherUsages_PaymentOrders_PaymentOrderId",
                        column: x => x.PaymentOrderId,
                        principalTable: "PaymentOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VoucherUsages_UserVouchers_UserId_VoucherId",
                        columns: x => new { x.UserId, x.VoucherId },
                        principalTable: "UserVouchers",
                        principalColumns: new[] { "UserId", "VoucherId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VoucherUsages_Vouchers_VoucherId",
                        column: x => x.VoucherId,
                        principalTable: "Vouchers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VoucherGrantRuns",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CampaignId = table.Column<int>(type: "integer", nullable: false),
                    RequestId = table.Column<Guid>(type: "uuid", nullable: false),
                    RequestFingerprint = table.Column<string>(type: "varchar(128)", nullable: false),
                    RulesSnapshot = table.Column<string>(type: "jsonb", nullable: false),
                    RulesVersion = table.Column<int>(type: "integer", nullable: false),
                    RequestedBy = table.Column<string>(type: "varchar(36)", nullable: false),
                    RequestedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    SnapshotAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    TotalRecipients = table.Column<int>(type: "integer", nullable: false),
                    GrantedCount = table.Column<int>(type: "integer", nullable: false),
                    AlreadyGrantedCount = table.Column<int>(type: "integer", nullable: false),
                    SkippedCount = table.Column<int>(type: "integer", nullable: false),
                    FailedCount = table.Column<int>(type: "integer", nullable: false),
                    LeaseToken = table.Column<Guid>(type: "uuid", nullable: true),
                    LeaseUntil = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LastError = table.Column<string>(type: "text", nullable: true),
                    StartedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FinishedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CancellationRequestedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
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
                    EnrolledCourses = table.Column<int>(type: "integer", nullable: false),
                    EnrolledExams = table.Column<int>(type: "integer", nullable: false),
                    EnrolledProductsTotal = table.Column<int>(type: "integer", nullable: false),
                    CertificateCount = table.Column<int>(type: "integer", nullable: false),
                    PaidAmount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    PublishedCourses = table.Column<int>(type: "integer", nullable: false),
                    PublishedExams = table.Column<int>(type: "integer", nullable: false),
                    PublishedProductsTotal = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    ReasonCode = table.Column<string>(type: "varchar(100)", nullable: true),
                    AttemptCount = table.Column<int>(type: "integer", nullable: false),
                    NextAttemptAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    GrantedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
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

            migrationBuilder.AddCheckConstraint(
                name: "CK_Vouchers_MaxDiscountAmount_NonNegative",
                table: "Vouchers",
                sql: "\"MaxDiscountAmount\" IS NULL OR \"MaxDiscountAmount\" > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Vouchers_MaxUsage_Quota",
                table: "Vouchers",
                sql: "\"MaxUsage\" = 0 OR \"CurrentUsage\" + \"ReservedUsage\" <= \"MaxUsage\"");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Vouchers_MinOrderAmount_NonNegative",
                table: "Vouchers",
                sql: "\"MinOrderAmount\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Vouchers_UsageCounters_NonNegative",
                table: "Vouchers",
                sql: "\"CurrentUsage\" >= 0 AND \"ReservedUsage\" >= 0");

            migrationBuilder.Sql(
                "CREATE UNIQUE INDEX \"IX_Vouchers_Code_Normalized\" ON \"Vouchers\" (UPPER(BTRIM(\"Code\"))) WHERE \"Code\" IS NOT NULL;");

            migrationBuilder.CreateIndex(
                name: "IX_UserVouchers_GrantRunId",
                table: "UserVouchers",
                column: "GrantRunId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentOrders_UserId_RequestId",
                table: "PaymentOrders",
                columns: new[] { "UserId", "RequestId" },
                unique: true,
                filter: "\"RequestId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_VoucherAdminAudits_ActorUserId_CreatedAt",
                table: "VoucherAdminAudits",
                columns: new[] { "ActorUserId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_VoucherAdminAudits_EntityType_EntityId_CreatedAt",
                table: "VoucherAdminAudits",
                columns: new[] { "EntityType", "EntityId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_VoucherGrantCampaigns_Status",
                table: "VoucherGrantCampaigns",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_VoucherGrantCampaigns_VoucherId",
                table: "VoucherGrantCampaigns",
                column: "VoucherId");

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
                name: "IX_VoucherUsages_PaymentOrderId",
                table: "VoucherUsages",
                column: "PaymentOrderId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VoucherUsages_UserId_VoucherId_Status",
                table: "VoucherUsages",
                columns: new[] { "UserId", "VoucherId", "Status" },
                unique: true,
                filter: "\"Status\" IN (0, 1)");

            migrationBuilder.CreateIndex(
                name: "IX_VoucherUsages_VoucherId_Status_ReservedUntil",
                table: "VoucherUsages",
                columns: new[] { "VoucherId", "Status", "ReservedUntil" });

            migrationBuilder.AddForeignKey(
                name: "FK_UserVouchers_VoucherGrantRuns_GrantRunId",
                table: "UserVouchers",
                column: "GrantRunId",
                principalTable: "VoucherGrantRuns",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserVouchers_Vouchers_VoucherId",
                table: "UserVouchers",
                column: "VoucherId",
                principalTable: "Vouchers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserVouchers_VoucherGrantRuns_GrantRunId",
                table: "UserVouchers");

            migrationBuilder.DropForeignKey(
                name: "FK_UserVouchers_Vouchers_VoucherId",
                table: "UserVouchers");

            migrationBuilder.DropTable(
                name: "VoucherAdminAudits");

            migrationBuilder.DropTable(
                name: "VoucherGrantRecipients");

            migrationBuilder.DropTable(
                name: "VoucherUsages");

            migrationBuilder.DropTable(
                name: "VoucherGrantRuns");

            migrationBuilder.DropTable(
                name: "VoucherGrantCampaigns");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Vouchers_MaxDiscountAmount_NonNegative",
                table: "Vouchers");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Vouchers_MaxUsage_Quota",
                table: "Vouchers");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Vouchers_MinOrderAmount_NonNegative",
                table: "Vouchers");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Vouchers_UsageCounters_NonNegative",
                table: "Vouchers");

            migrationBuilder.DropIndex(
                name: "IX_UserVouchers_GrantRunId",
                table: "UserVouchers");

            migrationBuilder.DropIndex(
                name: "IX_PaymentOrders_UserId_RequestId",
                table: "PaymentOrders");

            migrationBuilder.Sql(
                "DROP INDEX IF EXISTS \"IX_Vouchers_Code_Normalized\";");

            migrationBuilder.DropColumn(
                name: "MaxDiscountAmount",
                table: "Vouchers");

            migrationBuilder.DropColumn(
                name: "MinOrderAmount",
                table: "Vouchers");

            migrationBuilder.DropColumn(
                name: "ReservedUsage",
                table: "Vouchers");

            migrationBuilder.DropColumn(
                name: "GrantRunId",
                table: "UserVouchers");

            migrationBuilder.DropColumn(
                name: "GrantSource",
                table: "UserVouchers");

            migrationBuilder.DropColumn(
                name: "GrantedBy",
                table: "UserVouchers");

            migrationBuilder.DropColumn(
                name: "RevokeReason",
                table: "UserVouchers");

            migrationBuilder.DropColumn(
                name: "RevokedAt",
                table: "UserVouchers");

            migrationBuilder.DropColumn(
                name: "RevokedBy",
                table: "UserVouchers");

            migrationBuilder.DropColumn(
                name: "RequestFingerprint",
                table: "PaymentOrders");

            migrationBuilder.DropColumn(
                name: "RequestId",
                table: "PaymentOrders");

            migrationBuilder.DropColumn(
                name: "CreatorIdSnapshot",
                table: "PaymentOrderItems");

            migrationBuilder.DropColumn(
                name: "DiscountAmount",
                table: "PaymentOrderItems");

            migrationBuilder.DropColumn(
                name: "NetAmount",
                table: "PaymentOrderItems");

            migrationBuilder.AddForeignKey(
                name: "FK_UserVouchers_Vouchers_VoucherId",
                table: "UserVouchers",
                column: "VoucherId",
                principalTable: "Vouchers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
