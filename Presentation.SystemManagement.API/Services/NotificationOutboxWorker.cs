using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Presentation.Common.Constants;
using Presentation.Context.CoreDBModelContext;
using Presentation.Context.DTOs.Notification;
using Presentation.Models;
using Presentation.Services.Hubs;

namespace Presentation.SystemManagement.API.Services;

/// <summary>Xử lý hàng đợi thông báo do System Module tạo.</summary>
public sealed class NotificationOutboxWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<NotificationOutboxWorker> _logger;

    /// <summary>Khởi tạo worker với scope riêng cho mỗi sự kiện.</summary>
    public NotificationOutboxWorker(
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration,
        ILogger<NotificationOutboxWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _configuration = configuration;
        _logger = logger;
    }

    /// <summary>Gửi lại các thông báo đang chờ đến khi host dừng.</summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var reconnectDelay = TimeSpan.FromSeconds(5);
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // Register before the first drain so commits during startup stay queued.
                await using var listener = new NpgsqlConnection(
                    _configuration.GetConnectionString("DbConnection"));
                await listener.OpenAsync(stoppingToken);
                await using (var listen = new NpgsqlCommand(
                    "LISTEN edumy_notification_system", listener))
                {
                    await listen.ExecuteNonQueryAsync(stoppingToken);
                }

                while (!stoppingToken.IsCancellationRequested)
                {
                    long? id;
                    while ((id = await ClaimAsync(stoppingToken)).HasValue)
                        await DeliverAsync(id.Value, stoppingToken);

                    reconnectDelay = TimeSpan.FromSeconds(5);
                    // Also recover missed signals and run retries that are now due.
                    await listener.WaitAsync(TimeSpan.FromMinutes(1), stoppingToken);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Notification listener failed; reconnecting");
                try { await Task.Delay(reconnectDelay, stoppingToken); }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
                reconnectDelay = TimeSpan.FromSeconds(Math.Min(60, reconnectDelay.TotalSeconds * 2));
            }
        }
    }

    private async Task<long?> ClaimAsync(CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var now = DateTime.UtcNow;
        var rows = await db.NotificationOutbox.FromSqlInterpolated(
            $"""SELECT * FROM "NotificationOutbox" WHERE "SourceModule" = 'system' AND "DeliveredAt" IS NULL AND "NextAttemptAt" <= {now} AND ("LeaseUntil" IS NULL OR "LeaseUntil" < {now}) ORDER BY "NextAttemptAt", "Id" LIMIT 1 FOR UPDATE SKIP LOCKED""")
            .ToListAsync(cancellationToken);
        var item = rows.FirstOrDefault();
        if (item is null) return null;
        item.LeaseUntil = now.AddMinutes(2);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return item.Id;
    }

    private async Task DeliverAsync(long id, CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var notificationService = scope.ServiceProvider.GetRequiredService<Presentation.Services.Interfaces.INotificationService>();
        var item = await db.NotificationOutbox.SingleAsync(row => row.Id == id, cancellationToken);
        try
        {
            await notificationService.PushNotificationAsync(new PushNotificationRequest
            {
                EventKey = item.EventKey,
                UserId = item.RecipientUserId,
                NotificationTypeCode = item.TypeCode,
                Title = item.Title,
                Message = item.Content,
                TemplateData = item.TemplateData,
                ActionUrl = item.ActionUrl,
                EntityType = item.EntityType,
                EntityId = item.EntityId
            });
            item.DeliveredAt = DateTime.UtcNow;
            item.LeaseUntil = null;
            item.LastError = null;
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
        {
            item.AttemptCount++;
            item.LeaseUntil = null;
            item.LastError = ex.Message[..Math.Min(ex.Message.Length, 2000)];
            var delaySeconds = Math.Min(900, 5 * Math.Pow(2, Math.Min(item.AttemptCount, 8)));
            item.NextAttemptAt = DateTime.UtcNow.AddSeconds(delaySeconds);
            await db.SaveChangesAsync(cancellationToken);
            _logger.LogError(ex, "Notification event {EventKey} delivery failed", item.EventKey);
        }
    }
}
