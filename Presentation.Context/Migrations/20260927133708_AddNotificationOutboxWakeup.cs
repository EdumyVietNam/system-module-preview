using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Presentation.Context.Migrations
{
    /// <inheritdoc />
    public partial class AddNotificationOutboxWakeup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_NotificationOutbox_DeliveredAt_NextAttemptAt",
                table: "NotificationOutbox");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationOutbox_SourceModule_NextAttemptAt_Id",
                table: "NotificationOutbox",
                columns: new[] { "SourceModule", "NextAttemptAt", "Id" },
                filter: "\"DeliveredAt\" IS NULL");

            migrationBuilder.Sql("""
                CREATE FUNCTION "notify_notification_outbox"()
                RETURNS trigger
                LANGUAGE plpgsql
                AS $function$
                BEGIN
                    PERFORM pg_notify('edumy_notification_' || NEW."SourceModule", '');
                    RETURN NEW;
                END;
                $function$;

                CREATE TRIGGER "TR_NotificationOutbox_Notify"
                AFTER INSERT ON "NotificationOutbox"
                FOR EACH ROW
                EXECUTE FUNCTION "notify_notification_outbox"();
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP TRIGGER IF EXISTS "TR_NotificationOutbox_Notify" ON "NotificationOutbox";
                DROP FUNCTION IF EXISTS "notify_notification_outbox"();
                """);

            migrationBuilder.DropIndex(
                name: "IX_NotificationOutbox_SourceModule_NextAttemptAt_Id",
                table: "NotificationOutbox");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationOutbox_DeliveredAt_NextAttemptAt",
                table: "NotificationOutbox",
                columns: new[] { "DeliveredAt", "NextAttemptAt" });
        }
    }
}
