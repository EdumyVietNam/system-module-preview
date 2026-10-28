using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Presentation.Context.Migrations
{
    /// <inheritdoc />
    public partial class AllowMultipleVoucherGrants : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VoucherUsages_UserVouchers_UserId_VoucherId",
                table: "VoucherUsages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserVouchers",
                table: "UserVouchers");

            migrationBuilder.AddColumn<long>(
                name: "UserVoucherId",
                table: "VoucherUsages",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "Id",
                table: "UserVouchers",
                type: "bigint",
                nullable: false)
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.Sql(@"
                UPDATE ""VoucherUsages"" AS usage
                SET ""UserVoucherId"" = grant_row.""Id""
                FROM ""UserVouchers"" AS grant_row
                WHERE grant_row.""UserId"" = usage.""UserId""
                  AND grant_row.""VoucherId"" = usage.""VoucherId"";");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserVouchers",
                table: "UserVouchers",
                column: "Id");

            migrationBuilder.DropIndex(
                name: "IX_VoucherUsages_UserId_VoucherId_Status",
                table: "VoucherUsages");

            migrationBuilder.CreateIndex(
                name: "IX_VoucherUsages_UserVoucherId_Status",
                table: "VoucherUsages",
                columns: new[] { "UserVoucherId", "Status" },
                unique: true,
                filter: "\"Status\" IN (0, 1)");

            migrationBuilder.CreateIndex(
                name: "IX_UserVouchers_UserId_VoucherId",
                table: "UserVouchers",
                columns: new[] { "UserId", "VoucherId" });

            migrationBuilder.AddForeignKey(
                name: "FK_VoucherUsages_UserVouchers_UserVoucherId",
                table: "VoucherUsages",
                column: "UserVoucherId",
                principalTable: "UserVouchers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VoucherUsages_UserVouchers_UserVoucherId",
                table: "VoucherUsages");

            migrationBuilder.DropIndex(
                name: "IX_VoucherUsages_UserVoucherId_Status",
                table: "VoucherUsages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserVouchers",
                table: "UserVouchers");

            migrationBuilder.DropIndex(
                name: "IX_UserVouchers_UserId_VoucherId",
                table: "UserVouchers");

            migrationBuilder.DropColumn(
                name: "UserVoucherId",
                table: "VoucherUsages");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "UserVouchers");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserVouchers",
                table: "UserVouchers",
                columns: new[] { "UserId", "VoucherId" });

            migrationBuilder.CreateIndex(
                name: "IX_VoucherUsages_UserId_VoucherId_Status",
                table: "VoucherUsages",
                columns: new[] { "UserId", "VoucherId", "Status" },
                unique: true,
                filter: "\"Status\" IN (0, 1)");

            migrationBuilder.AddForeignKey(
                name: "FK_VoucherUsages_UserVouchers_UserId_VoucherId",
                table: "VoucherUsages",
                columns: new[] { "UserId", "VoucherId" },
                principalTable: "UserVouchers",
                principalColumns: new[] { "UserId", "VoucherId" },
                onDelete: ReferentialAction.Restrict);
        }
    }
}
