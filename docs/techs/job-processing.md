# Job Processing System

## Mục lục

- [Giới thiệu](#gi%E1%BB%9Bi-thi%E1%BB%87u)
    - [Vấn đề](#v%E1%BA%A5n-%C4%91%E1%BB%81)
    - [Giải pháp](#gi%E1%BA%A3i-ph%C3%A1p)
- [Kiến trúc](#ki%E1%BA%BFn-tr%C3%BAc)
    - [Sơ đồ lớp](#s%C6%A1-%C4%91%E1%BB%93-l%E1%BB%9Bp)
    - [Sơ đồ phụ thuộc](#s%C6%A1-%C4%91%E1%BB%93-ph%E1%BB%A5-thu%E1%BB%99c-dependency)
- [Luồng xử lý](#lu%E1%BB%93ng-x%E1%BB%AD-l%C3%BD)
    - [Xử lý trực tiếp](#1-x%E1%BB%AD-l%C3%BD-tr%E1%BB%B1c-ti%E1%BA%BFp-direct-handle)
    - [Publisher-Consumer](#2-publisher-consumer-fire--forget)
- [Các thành phần](#c%C3%A1c-th%C3%A0nh-ph%E1%BA%A7n)
- [Code chi tiết](#code-chi-ti%E1%BA%BFt)
    - [JobBase](#jobbases)
    - [JobResult](#jobresult)
    - [JobItem](#jobitem)
    - [JobBuffer](#jobbuffer)
    - [IJobHandler](#ijobhandler)
    - [IJobPublisher](#ijobpublisher)
    - [JobPublisher](#jobpublisher)
    - [JobConsumerService](#jobconsumerservice)
    - [EmailJobHandler](#emailjobhandler)
    - [VideoProcessingJobHandler](#videoprocessingjobhandler)
    - [IJobProgressTracker và JobProgressTracker](#ijobprogresstracker-v%C3%A0-jobprogresstracker)
- [Cách dùng](#c%C3%A1ch-d%C3%B9ng)
    - [Direct Handle](#inject-v%C3%A0-x%E1%BB%AD-l%C3%BD-tr%E1%BB%B1c-ti%E1%BA%BFp)
    - [Publisher-Consumer](#publisher-consumer-fire--forget)
    - [Tra cứu tiến độ job](#tra-c%E1%BB%A9u-ti%E1%BA%BFn-%C4%91%E1%BB%99-job)
- [DI Registration](#di-registration)
    - [Program.cs](#programcs)
    - [ServicesModule (Autofac)](#servicesmodule-autofac)
- [Hướng dẫn mở rộng](#h%C6%B0%E1%BB%9Bng-d%E1%BA%ABn-m%E1%BB%9F-r%E1%BB%99ng)
    - [Thêm job + handler mới](#th%C3%AAm-job--handler-m%E1%BB%9Bi)
    - [Tăng số consumer](#t%C4%83ng-s%E1%BB%91-consumer)
- [Quy tắc chung](#quy-t%E1%BA%AFc-chung)
- [Checklist](#checklist)

---

## Giới thiệu

Job Processing System là một **generic job pipeline** cho phép định nghĩa và xử lý các tác vụ bất đồng bộ thông qua interface `IJobHandler<TJob>`. Hệ thống chạy hoàn toàn in-process, không phụ thuộc queue ngoài (Redis, RabbitMQ...).

### Vấn đề

Trong hệ thống thực tế, có nhiều tác vụ cần xử lý bất đồng bộ:

- Gửi email (SMTP)
- Xử lý video (encode, upload)
- Đồng bộ dữ liệu
- Tạo báo cáo

Nếu mỗi loại tác vụ có interface riêng, code sẽ phình to và khó bảo trì khi cần thêm logic xuyên suốt (retry, logging, tracing, back-pressure).

### Giải pháp

`IJobHandler<TJob>` — một **generic interface duy nhất** cho tất cả job. Hệ thống cung cấp:

| Tính năng             | Cơ chế                                                                |
| --------------------- | --------------------------------------------------------------------- |
| Queue in-memory       | `System.Threading.Channels.Channel<T>` (bounded 1000)                 |
| Đa luồng              | 4 consumer tasks song song                                            |
| Back-pressure         | `FullMode = Wait` — block producer khi queue đầy                      |
| Retry                 | Tối đa 3 lần, re-enqueue tự động                                      |
| Graceful shutdown     | Bắt `OperationCanceledException`                                      |
| Crash isolation       | Mỗi consumer có try-catch riêng                                       |
| **Progress tracking** | **`JobProgressTracker` — ConcurrentDictionary + auto-cleanup 2 phút** |

---

## Kiến trúc

### Sơ đồ lớp

```
Presentation.Common.Constants
│
├── JobType (enum)         ← Email
├── JobProgressStatus (enum) ← Pending, Processing, Completed, Failed
│
Presentation.Common.Jobs
│
├── JobBase (abstract record)  ← Id, CreatedAt, CorrelationId, Priority, Metadata
├── JobResult (record)         ← Success, ErrorMessage, JobId + Ok() / Fail()
├── JobItem (class)            ← Job, RetryCount, MaxRetries
│
├── IJobHandler<TJob>          ← HandleAsync(TJob) → JobResult
├── IJobPublisher              ← PublishAsync(JobBase) → JobId
├── IJobProgressTracker        ← Track / MarkProcessing / MarkCompleted / MarkFailed / GetProgress
│
├── JobProgressInfo (class)    ← JobId, JobType, Status, CreatedAt, CompletedAt, ErrorMessage
│
├── Job/EmailJob (record)     ← To, Subject, Body, ...
└── Video/VideoProcessingJob (record) ← VideoId, TempFilePath, OriginalFileName, ...

Presentation.Services.Jobs
│
├── JobBuffer (sealed, singleton)    ← Channel<JobItem> (bounded 1000)
├── JobPublisher (class)             ← IJobPublisher implementation
├── JobConsumerService (BackgroundService) ← 4 consumers, resolve handler via reflection
├── JobProgressTracker (sealed, singleton) ← ConcurrentDictionary + Timer cleanup 2 phút
│
├── Handlers/EmailJobHandler        ← IJobHandler<EmailJob>
└── Handlers/VideoProcessingJobHandler ← IJobHandler<VideoProcessingJob>
```

### Sơ đồ phụ thuộc

```
Presentation.CourseManagement.API
        │
        ▼
Presentation.Extensions  ←─── Autofac Modules (ServicesModule)
        │
        ▼
Presentation.Services    ←─── JobPublisher, JobConsumerService, JobProgressTracker, Handlers
        │
        ▼
Presentation.Repository
        │
        ▼
Presentation.Context
        │
        ▼
Presentation.Models     ←─── SmtpConfiguration, VideoProcessingConfiguration
        │
        ▼
Presentation.Common     ←─── IJobHandler<T>, JobBase, JobResult, JobItem, IJobPublisher,
                             IJobProgressTracker, JobProgressInfo, JobType, JobProgressStatus
```

---

## Luồng xử lý

### 1. Xử lý trực tiếp (Direct Handle)

Service inject `IJobHandler<TJob>` và gọi `HandleAsync()` đồng bộ:

```
┌──────────┐    HandleAsync()    ┌──────────────────┐
│ Service  │ ──────────────────→ │ EmailJobHandler  │
│ (bất kỳ) │                     │                  │
│          │ ←────────────────── │                  │
└──────────┘   Trả về JobResult  └──────────────────┘
```

Dùng khi cần kết quả ngay (OTP, xác nhận).

### 2. Publisher-Consumer (Fire & Forget)

Service gọi `IJobPublisher.PublishAsync()` — job vào queue, consumer đa luồng xử lý sau:

```
                            ┌─────────────────────────────────────────┐
  Service                   │         JobConsumerService               │
 (HTTP Request)             │          (BackgroundService)             │
      │                     │           ┌ ─ ─ ─ ─ ─ ─ ┐               │
      │  PublishAsync()     │           │ Consumer 1   │               │
      ├──→ JobPublisher     │           └ ─ ─ ─ ─ ─ ─ ┘               │
      │    └──→ Track()     │   ┌──────────────────┐  ┌ ─ ─ ─ ─ ─ ─ ┐ │
      │         (Pending)   │   │   JobBuffer       │  │ Consumer 2   │ │
      │                     │   │ (Singleton Queue) │  └ ─ ─ ─ ─ ─ ─ ┘ │
      │                     │   │                   │  ┌ ─ ─ ─ ─ ─ ─ ┐ │
      │                     │   │  ┌─── Job ───┐    │  │ Consumer 3   │ │
      │                     │   │  │ EmailJob  │    │  └ ─ ─ ─ ─ ─ ─ ┘ │
      │                     │   │  └───────────┘    │  ┌ ─ ─ ─ ─ ─ ─ ┐ │
      │                     │   │  ┌─── Job ───┐    │  │ Consumer 4   │ │
      │                     │   │  │ VideoJob  │    │  └ ─ ─ ─ ─ ─ ─ ┘ │
      │                     │   │  └───────────┘    │       │
      │                     │   └──────────────────┘       │
      │                     │       │ MarkProcessing()      ▼
      │                     │       ├───────────────── IJobHandler<T>.HandleAsync()
      │                     │       │                      │
      │                     │       │               ┌──────┴──────┐
      │                     │       │               │  Success?   │
      │                     │       │               └──────┬──────┘
      └─ JobId ─────────────┘       │              Yes     │      No
                                     │              │              │
                                     │     MarkCompleted()   RetryCount < MaxRetries?
                                     │              │         Yes│         │No
                                     │              │     re-enqueue   MarkFailed()
                                     │              │      (Pending)    (Failed)
                                     ▼              ▼         ▼           ▼
                                ┌──────────────────────────────────────────┐
                                │     JobProgressTracker (RAM)              │
                                │  auto-cleanup Completed/Failed sau 2 phút │
                                └──────────────────────────────────────────┘
```

---

## Các thành phần

### Presentation.Common.Constants

| File                 | Kiểu           | Vai trò                                                                         |
| -------------------- | -------------- | ------------------------------------------------------------------------------- |
| `GeneralConstant.cs` | `enum`         | `JobType` (Email), `JobProgressStatus` (Pending, Processing, Completed, Failed) |
| `EnumExtension.cs`   | `static class` | `JobTypeExtensions.ToJobTypeName()`                                             |

### Presentation.Common.Jobs

| File                          | Kiểu              | Vai trò                                                                     |
| ----------------------------- | ----------------- | --------------------------------------------------------------------------- |
| `JobBase.cs`                  | `abstract record` | Base cho tất cả job models                                                  |
| `JobResult.cs`                | `record`          | Kết quả xử lý — `Ok()` / `Fail()`                                           |
| `JobItem.cs`                  | `class`           | Payload trong queue: job + retry metadata                                   |
| `IJobHandler.cs`              | `interface`       | Generic contract — `HandleAsync(TJob)` → `JobResult`                        |
| `IJobPublisher.cs`            | `interface`       | Enqueue job vào pipeline — trả về `JobId`                                   |
| `IJobProgressTracker.cs`      | `interface`       | Track tiến độ job trong RAM                                                 |
| `JobProgressInfo.cs`          | `class`           | Thông tin job: JobId, JobType, Status, CreatedAt, CompletedAt, ErrorMessage |
| `Job/EmailJob.cs`             | `record`          | Job model cho gửi email                                                     |
| `Video/VideoProcessingJob.cs` | `record`          | Job model cho xử lý video                                                   |

### Presentation.Services.Jobs

| File                                    | Kiểu                       | Vai trò                                                                               |
| --------------------------------------- | -------------------------- | ------------------------------------------------------------------------------------- |
| `JobBuffer.cs`                          | `sealed class` (singleton) | Queue in-memory (`Channel<JobItem>`, bounded 1000)                                    |
| `JobPublisher.cs`                       | `class`                    | Implementation — ghi `JobItem` vào `JobBuffer` + Track tiến độ                        |
| `JobConsumerService.cs`                 | `BackgroundService`        | Đa luồng (4 consumer) — đọc queue → resolve handler → xử lý → retry + Track lifecycle |
| `JobProgressTracker.cs`                 | `sealed class` (singleton) | `ConcurrentDictionary` + Timer cleanup 30s, xoá Completed/Failed sau 2 phút           |
| `Handlers/EmailJobHandler.cs`           | `class`                    | Handler gửi email — `IJobHandler<EmailJob>`                                           |
| `Handlers/VideoProcessingJobHandler.cs` | `class`                    | Handler xử lý video — `IJobHandler<VideoProcessingJob>`                               |

---

## Code chi tiết

### JobBase

```csharp
// Presentation.Common/Jobs/JobBase.cs
namespace Presentation.Common.Jobs;

public abstract record JobBase
{
    public string Id { get; init; } = Guid.NewGuid().ToString();
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public int Priority { get; set; }
    public Dictionary<string, object?>? Metadata { get; set; }
}
```

### JobResult

```csharp
// Presentation.Common/Jobs/JobResult.cs
namespace Presentation.Common.Jobs;

public record JobResult
{
    public bool Success { get; init; }
    public string? ErrorMessage { get; init; }
    public string? JobId { get; init; }

    public static JobResult Ok(string? jobId = null) =>
        new() { Success = true, JobId = jobId };

    public static JobResult Fail(string error, string? jobId = null) =>
        new() { Success = false, ErrorMessage = error, JobId = jobId };
}
```

### JobItem

```csharp
// Presentation.Common/Jobs/JobItem.cs
namespace Presentation.Common.Jobs;

public class JobItem
{
    public string JobId { get; init; } = Guid.NewGuid().ToString();
    public required JobBase Job { get; init; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public int RetryCount { get; set; }
    public int MaxRetries { get; init; } = 3;
}
```

### JobBuffer

```csharp
// Presentation.Services/Jobs/JobBuffer.cs
namespace Presentation.Services.Jobs;

public sealed class JobBuffer
{
    private readonly System.Threading.Channels.Channel<JobItem> _channel;

    public JobBuffer()
    {
        var options = new BoundedChannelOptions(1000)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleWriter = false,
            SingleReader = false
        };

        _channel = System.Threading.Channels.Channel.CreateBounded<JobItem>(options);
    }

    public ChannelWriter<JobItem> Writer => _channel.Writer;
    public ChannelReader<JobItem> Reader => _channel.Reader;
}
```

### IJobHandler

```csharp
// Presentation.Common/Jobs/Interfaces/IJobHandler.cs
using Presentation.Common.Constants;

namespace Presentation.Common.Jobs;

public interface IJobHandler<in TJob> where TJob : JobBase
{
    JobType JobType { get; }
    Task<JobResult> HandleAsync(
        TJob job,
        CancellationToken cancellationToken = default);
}
```

> `JobType` enum được định nghĩa trong `Presentation.Common.Constants`, không còn ở `Presentation.Common.Jobs`.

### IJobPublisher

```csharp
// Presentation.Common/Jobs/Interfaces/IJobPublisher.cs
namespace Presentation.Common.Jobs;

public interface IJobPublisher
{
    Task<string> PublishAsync(
        JobBase job,
        CancellationToken cancellationToken = default);
}
```

### JobPublisher

```csharp
// Presentation.Services/Jobs/JobPublisher.cs
namespace Presentation.Services.Jobs;

public class JobPublisher : IJobPublisher
{
    private readonly JobBuffer _buffer;
    private readonly JobProgressTracker _progressTracker;
    private readonly ILogger<JobPublisher> _logger;

    public JobPublisher(
        JobBuffer buffer,
        JobProgressTracker progressTracker,
        ILogger<JobPublisher> logger)
    {
        _buffer = buffer;
        _progressTracker = progressTracker;
        _logger = logger;
    }

    public async Task<string> PublishAsync(
        JobBase job,
        CancellationToken cancellationToken = default)
    {
        var item = new JobItem
        {
            Job = job,
            RetryCount = 0,
            MaxRetries = 3
        };

        await _buffer.Writer.WriteAsync(item, cancellationToken);

        // Track tiến độ lên RAM ngay sau khi publish
        _progressTracker.Track(item.JobId, job.GetType().Name);

        _logger.LogDebug(
            "Published job {JobId} | type: {JobType}",
            item.JobId, job.GetType().Name);

        return item.JobId;
    }
}
```

### JobConsumerService

```csharp
// Presentation.Services/Jobs/JobConsumerService.cs
namespace Presentation.Services.Jobs;

public sealed class JobConsumerService : BackgroundService
{
    private const int DegreeOfParallelism = 4;

    private readonly JobBuffer _buffer;
    private readonly JobProgressTracker _progressTracker;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<JobConsumerService> _logger;

    public JobConsumerService(
        JobBuffer buffer,
        JobProgressTracker progressTracker,
        IServiceScopeFactory scopeFactory,
        ILogger<JobConsumerService> logger) { ... }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var consumers = Enumerable
            .Range(0, DegreeOfParallelism)
            .Select(i => ConsumeLoopAsync(i, stoppingToken));

        await Task.WhenAll(consumers);
    }

    private async Task ConsumeLoopAsync(int consumerId, CancellationToken ct)
    {
        await foreach (var item in _buffer.Reader.ReadAllAsync(ct))
        {
            using var scope = _scopeFactory.CreateScope();
            await ProcessJobAsync(consumerId, item, scope.ServiceProvider, ct);
        }
    }

    private async Task ProcessJobAsync(
        int consumerId, JobItem item,
        IServiceProvider provider, CancellationToken ct)
    {
        // 1. Track Processing
        _progressTracker.MarkProcessing(item.JobId);

        try
        {
            // 2. Resolve handler via reflection
            var jobType = item.Job.GetType();
            var handlerType = typeof(IJobHandler<>).MakeGenericType(jobType);
            var handler = provider.GetRequiredService(handlerType);

            var handleAsync = handlerType.GetMethod(
                nameof(IJobHandler<JobBase>.HandleAsync),
                new[] { jobType, typeof(CancellationToken) })!;

            var task = (Task<JobResult>)handleAsync.Invoke(
                handler, [item.Job, ct])!;

            var result = await task;

            if (!result.Success)
            {
                // 3a. Retry hoặc MarkFailed
                if (item.RetryCount < item.MaxRetries)
                {
                    item.RetryCount++;
                    await _buffer.Writer.WriteAsync(item, ct);
                }
                else
                {
                    _progressTracker.MarkFailed(item.JobId,
                        result.ErrorMessage ?? "Exhausted retries");
                }
            }
            else
            {
                // 3b. MarkCompleted
                _progressTracker.MarkCompleted(item.JobId);
            }
        }
        catch (OperationCanceledException)
        {
            _progressTracker.MarkFailed(item.JobId, "Operation was cancelled");
        }
        catch (Exception ex)
        {
            _progressTracker.MarkFailed(item.JobId, ex.Message);
        }
    }
}
```

**Đặc điểm đa luồng:**

| Yếu tố            | Giá trị                                           |
| ----------------- | ------------------------------------------------- |
| Số consumer       | 4 (`DegreeOfParallelism`)                         |
| Queue type        | Bounded (1000), `SingleReader = false`            |
| Back-pressure     | `FullMode = Wait` — publisher block nếu queue đầy |
| Retry             | Tối đa 3 lần, re-enqueue nếu thất bại             |
| Graceful shutdown | `OperationCanceledException` được bắt             |
| Crash isolation   | Mỗi consumer có try-catch riêng                   |

### EmailJobHandler

```csharp
// Presentation.Services/Jobs/Handlers/EmailJobHandler.cs
namespace Presentation.Services.Jobs;

public class EmailJobHandler : IJobHandler<EmailJob>
{
    private readonly SmtpConfiguration _options;
    private readonly ILogger<EmailJobHandler> _logger;

    public JobType JobType => JobType.Email;

    public async Task<JobResult> HandleAsync(
        EmailJob job,
        CancellationToken cancellationToken = default)
    {
        if (!_options.EnableEmail || string.IsNullOrWhiteSpace(_options.Host))
            return JobResult.Ok(job.Id);

        using var client = new SmtpClient(_options.Host, _options.Port)
        {
            Credentials = new NetworkCredential(
                _options.Username, _options.Password),
            EnableSsl = _options.UseSsl
        };

        await client.SendMailAsync(mailMessage, cancellationToken);
        return JobResult.Ok(job.Id);
    }
}
```

### VideoProcessingJobHandler

```csharp
// Presentation.Services/Jobs/Handlers/VideoProcessingJobHandler.cs
namespace Presentation.Services.Jobs.Handlers;

public class VideoProcessingJobHandler : IJobHandler<VideoProcessingJob>
{
    // Pipeline 4 bước:
    // 1. FFprobe → metadata (duration, width, height, codec, fps, bitrate...)
    // 2. FFmpeg → encode sang WebM (AV1 360p 24fps Opus)
    // 3. Upload lên Supabase Storage
    // 4. Lưu CDN URL + metadata vào database

    public async Task<JobResult> HandleAsync(
        VideoProcessingJob job,
        CancellationToken cancellationToken = default)
    {
        // Xem code đầy đủ tại file tương ứng
    }
}
```

### IJobProgressTracker và JobProgressTracker

```csharp
// Presentation.Common/Jobs/Interfaces/IJobProgressTracker.cs
namespace Presentation.Common.Jobs;

public interface IJobProgressTracker
{
    void Track(string jobId, string jobType);
    void MarkProcessing(string jobId);
    void MarkCompleted(string jobId, string? result = null);
    void MarkFailed(string jobId, string error);
    JobProgressInfo? GetProgress(string jobId);
}
```

```csharp
// Presentation.Common/Jobs/JobProgressInfo.cs
namespace Presentation.Common.Jobs;

public class JobProgressInfo
{
    public required string JobId { get; init; }
    public required string JobType { get; init; }
    public JobProgressStatus Status { get; set; }
    public DateTime CreatedAt { get; init; }
    public DateTime? CompletedAt { get; set; }
    public string? ErrorMessage { get; set; }
}
```

```csharp
// Presentation.Services/Jobs/JobProgressTracker.cs
namespace Presentation.Services.Jobs;

public sealed class JobProgressTracker : IJobProgressTracker, IDisposable
{
    private static readonly TimeSpan CleanupInterval = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan ExpirationDelay = TimeSpan.FromMinutes(2);

    private readonly ConcurrentDictionary<string, JobProgressInfo> _jobs = new();
    private readonly ILogger<JobProgressTracker> _logger;
    private readonly Timer _cleanupTimer;

    public JobProgressTracker(ILogger<JobProgressTracker> logger)
    {
        _logger = logger;
        _cleanupTimer = new Timer(
            CleanupExpired, null,
            CleanupInterval, CleanupInterval);
    }

    public void Track(string jobId, string jobType)
    {
        _jobs[jobId] = new JobProgressInfo
        {
            JobId = jobId,
            JobType = jobType,
            Status = JobProgressStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void MarkProcessing(string jobId)
    {
        if (_jobs.TryGetValue(jobId, out var info))
            info.Status = JobProgressStatus.Processing;
    }

    public void MarkCompleted(string jobId, string? result = null)
    {
        if (_jobs.TryGetValue(jobId, out var info))
        {
            info.Status = JobProgressStatus.Completed;
            info.CompletedAt = DateTime.UtcNow;
        }
    }

    public void MarkFailed(string jobId, string error)
    {
        if (_jobs.TryGetValue(jobId, out var info))
        {
            info.Status = JobProgressStatus.Failed;
            info.ErrorMessage = error;
            info.CompletedAt = DateTime.UtcNow;
        }
    }

    public JobProgressInfo? GetProgress(string jobId)
    {
        _jobs.TryGetValue(jobId, out var info);
        return info;
    }

    private void CleanupExpired(object? state)
    {
        var cutoff = DateTime.UtcNow - ExpirationDelay;

        foreach (var kvp in _jobs)
        {
            if (kvp.Value.Status is JobProgressStatus.Completed
                    or JobProgressStatus.Failed
                && kvp.Value.CompletedAt <= cutoff)
            {
                _jobs.TryRemove(kvp.Key, out _);
            }
        }
    }

    public void Dispose() => _cleanupTimer.Dispose();
}
```

---

## Cách dùng

### Inject và xử lý trực tiếp

```csharp
public class AuthService
{
    private readonly IJobHandler<EmailJob> _emailHandler;

    public AuthService(IJobHandler<EmailJob> emailHandler)
    {
        _emailHandler = emailHandler;
    }

    public async Task SendOtpAsync(string email, string otp)
    {
        var result = await _emailHandler.HandleAsync(new EmailJob
        {
            To = email,
            Subject = "Mã OTP của bạn",
            Body = $"Mã OTP là: <b>{otp}</b>"
        });

        if (!result.Success)
            // Xử lý thất bại
    }
}
```

### Publisher-Consumer (Fire & Forget)

```csharp
public class NotificationService
{
    private readonly IJobPublisher _publisher;

    public NotificationService(IJobPublisher publisher)
    {
        _publisher = publisher;
    }

    public async Task<string> SendWelcomeEmailAsync(string email)
    {
        var jobId = await _publisher.PublishAsync(new EmailJob
        {
            To = email,
            Subject = "Chào mừng bạn",
            Body = "<h1>Welcome!</h1>"
        });

        return jobId; // Trả về ngay, không đợi gửi xong
    }
}
```

### Tra cứu tiến độ job

Inject `JobProgressTracker` để tra cứu trạng thái job bất kỳ lúc nào, không cần query DB:

```csharp
public class JobController : ControllerBase
{
    private readonly JobProgressTracker _tracker;

    public JobController(JobProgressTracker tracker)
    {
        _tracker = tracker;
    }

    [HttpGet("jobs/{jobId}")]
    public IActionResult GetJobStatus(string jobId)
    {
        var progress = _tracker.GetProgress(jobId);

        if (progress == null)
            return NotFound(new { error = "Job not found or expired" });

        return Ok(new
        {
            jobId = progress.JobId,
            type = progress.JobType,
            status = progress.Status.ToString(),
            createdAt = progress.CreatedAt,
            completedAt = progress.CompletedAt,
            error = progress.ErrorMessage
        });
    }
}
```

---

## DI Registration

### Program.cs

```csharp
// JobBuffer là Singleton — tất cả consumer share cùng queue
builder.Services.AddSingleton<Presentation.Services.Jobs.JobBuffer>();

// JobConsumerService là BackgroundService — chạy ngầm suốt vòng đời app
builder.Services.AddHostedService<Presentation.Services.Jobs.JobConsumerService>();
```

### ServicesModule (Autofac)

```csharp
// Presentation.Extensions/AutofacDependencies/ServicesModule.cs
public class ServicesModule : Autofac.Module
{
    protected override void Load(ContainerBuilder builder)
    {
        // Scan tất cả class trong Presentation.Services, trừ JobProgressTracker
        builder.RegisterAssemblyTypes(Assembly.Load("Presentation.Services"))
            .Except<JobProgressTracker>()
            .AsImplementedInterfaces()
            .InstancePerLifetimeScope();

        // JobProgressTracker phải là Singleton — đăng ký riêng
        builder.RegisterType<JobProgressTracker>()
            .As<IJobProgressTracker>()
            .AsSelf()
            .SingleInstance();
    }
}
```

🔴 **Quan trọng:** `JobProgressTracker` bị exclude khỏi assembly scan vì scan sẽ đăng ký nó với `InstancePerLifetimeScope`, nhưng tracker cần là `Singleton` (dùng chung toàn app). `.Except<T>()` loại bỏ khỏi batch scan, sau đó đăng ký thủ công với `.SingleInstance()`.

---

## Hướng dẫn mở rộng

### Thêm job + handler mới

**Bước 1:** Định nghĩa job model trong `Presentation.Common/Jobs/{Domain}/`:

```csharp
// Presentation.Common/Jobs/DataSync/DataSyncJob.cs
namespace Presentation.Common.Jobs.DataSync;

public record DataSyncJob : JobBase
{
    public required string Source { get; set; }
    public required string Target { get; set; }
}
```

**Bước 2:** Thêm enum value trong `Presentation.Common.Constants.GeneralConstant`:

```csharp
// Presentation.Common/Constants/GeneralConstant.cs
public enum JobType
{
    Email,
    DataSync    // ← thêm
}
```

**Bước 3:** Implement handler trong `Presentation.Services/Jobs/Handlers/`:

```csharp
// Presentation.Services/Jobs/Handlers/DataSyncJobHandler.cs
namespace Presentation.Services.Jobs.Handlers;

public class DataSyncJobHandler : IJobHandler<DataSyncJob>
{
    public JobType JobType => JobType.DataSync;

    public async Task<JobResult> HandleAsync(
        DataSyncJob job,
        CancellationToken ct)
    {
        try
        {
            // Logic đồng bộ dữ liệu...
            return JobResult.Ok(job.Id);
        }
        catch (Exception ex)
        {
            return JobResult.Fail(ex.Message, job.Id);
        }
    }
}
```

**Kết quả:** Không cần:

- Đăng ký DI thủ công (Autofac scan tự động)
- Sửa Program.cs (trừ khi có config mới)
- Thêm NuGet package

### Tăng số consumer

```csharp
// Presentation.Services/Jobs/JobConsumerService.cs
private const int DegreeOfParallelism = 8; // tuỳ tài nguyên hệ thống
```

---

## Quy tắc chung

### Direct Handle

1. **Inject generic handler, không inject implementation cụ thể** — `IJobHandler<EmailJob>` thay vì `EmailJobHandler`.
2. **Dùng `CorrelationId`** để trace một nghiệp vụ xuyên suốt nhiều job.
3. **Không throw exception từ handler** — luôn return `JobResult.Fail()`.
4. **Dùng `JobResult.Ok/Fail` static factory**.
5. **Config riêng từng handler** dùng Options pattern.
6. **Thêm `JobType` enum value** trong `Presentation.Common.Constants.GeneralConstant` mỗi khi có loại job mới.

### Publisher-Consumer

7. **Dùng Publish khi không cần đợi kết quả** — trả response nhanh.
8. **Dùng Handle trực tiếp khi cần kết quả ngay** — OTP, xác nhận.
9. **Không inject `JobBuffer`** vào service layer — luôn qua `IJobPublisher`.
10. **Log JobId** khi publish — trace được toàn bộ vòng đời job.

### Progress Tracking

11. **Không query DB để check job status** — dùng `JobProgressTracker.GetProgress(jobId)`.
12. **Job tự động cleanup sau 2 phút** ở trạng thái `Completed`/`Failed`.
13. **Duration trong RAM ngắn** — chỉ dùng cho polling real-time, không dùng cho audit.
14. **Inject `JobProgressTracker` (concrete class)** ở nơi cần tra cứu, không inject interface trừ khi singleton scope.

---

## Checklist

### Kiến trúc tổng thể

```
Presentation.Common/Constants/
├── GeneralConstant.cs     ← JobType, JobProgressStatus enums
└── EnumExtension.cs       ← JobTypeExtensions

Presentation.Common/Jobs/
├── JobBase.cs              ← Base record cho tất cả job
├── JobResult.cs            ← Kết quả xử lý
├── JobItem.cs              ← Payload trong queue
├── IJobHandler.cs          ← Generic interface cho handler
├── IJobPublisher.cs        ← Interface enqueue job
├── IJobProgressTracker.cs  ← Interface track tiến độ
├── JobProgressInfo.cs      ← Model thông tin job trong RAM
├── Job/
│   └── EmailJob.cs         ← Job gửi email
└── Video/
    └── VideoProcessingJob.cs ← Job xử lý video

Presentation.Services/Jobs/
├── JobBuffer.cs            ← Singleton queue (Channel<JobItem>)
├── JobPublisher.cs         ← Implementation enqueue + Track
├── JobConsumerService.cs   ← BackgroundService đa luồng + Track lifecycle
├── JobProgressTracker.cs   ← ConcurrentDictionary + auto-cleanup
└── Handlers/
    ├── EmailJobHandler.cs      ← IJobHandler<EmailJob>
    └── VideoProcessingJobHandler.cs ← IJobHandler<VideoProcessingJob>

Presentation.Extensions/AutofacDependencies/
└── ServicesModule.cs       ← Register tracker as Singleton (excluded from scan)

Presentation.CourseManagement.API/
└── Program.cs              ← Register JobBuffer + JobConsumerService
```

### Khi thêm job mới

```
1. Thêm enum value vào GeneralConstant.cs (JobType)
2. Tạo job model record trong Presentation.Common/Jobs/{Domain}/
3. Tạo handler class implement IJobHandler<TJob> trong Services/Jobs/Handlers/
4. (Không cần sửa Program.cs hay DI registration)
```

### Quy tắc vàng

- `JobBase` là abstract record — các job model phải extends và cũng là record.
- `JobResult` dùng static factory `Ok()` / `Fail()`.
- Luôn log `Information` khi thành công, `Error` khi thất bại.
- Luôn catch exception và return `JobResult.Fail()`, không throw ra ngoài.
- `JobType` enum ở `Constants`, không ở `Jobs`.
- `JobProgressTracker` là Singleton — inject concrete class, không inject interface (trừ khi cùng Singleton scope).
