using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Presentation.Context.Migrations
{
    /// <inheritdoc />
    public partial class addFieldVideoManagementBuffer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AudioBitrate",
                table: "Videos",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AudioCodec",
                table: "Videos",
                type: "varchar(50)",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<long>(
                name: "Bitrate",
                table: "Videos",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Codec",
                table: "Videos",
                type: "varchar(50)",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<double>(
                name: "Duration",
                table: "Videos",
                type: "double",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EncodedFileName",
                table: "Videos",
                type: "varchar(500)",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<long>(
                name: "EncodedFileSize",
                table: "Videos",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EncoderPreset",
                table: "Videos",
                type: "varchar(50)",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "ErrorMessage",
                table: "Videos",
                type: "varchar(2000)",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<double>(
                name: "FPS",
                table: "Videos",
                type: "double",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Height",
                table: "Videos",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobId",
                table: "Videos",
                type: "varchar(100)",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "MaxRetries",
                table: "Videos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "OriginalFileName",
                table: "Videos",
                type: "varchar(500)",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<long>(
                name: "OriginalFileSize",
                table: "Videos",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RetryCount",
                table: "Videos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "StoragePath",
                table: "Videos",
                type: "varchar(1000)",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "TempFilePath",
                table: "Videos",
                type: "varchar(1000)",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<byte>(
                name: "VideoStatus",
                table: "Videos",
                type: "tinyint unsigned",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<int>(
                name: "Width",
                table: "Videos",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Videos_JobId",
                table: "Videos",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_Videos_VideoStatus",
                table: "Videos",
                column: "VideoStatus");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Videos_JobId",
                table: "Videos");

            migrationBuilder.DropIndex(
                name: "IX_Videos_VideoStatus",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "AudioBitrate",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "AudioCodec",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "Bitrate",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "Codec",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "Duration",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "EncodedFileName",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "EncodedFileSize",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "EncoderPreset",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "ErrorMessage",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "FPS",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "Height",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "JobId",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "MaxRetries",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "OriginalFileName",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "OriginalFileSize",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "RetryCount",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "StoragePath",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "TempFilePath",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "VideoStatus",
                table: "Videos");

            migrationBuilder.DropColumn(
                name: "Width",
                table: "Videos");
        }
    }
}
