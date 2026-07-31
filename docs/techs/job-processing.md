# Job Processing System

## Mục lục

- [Giới thiệu](#gi%E1%BB%9Bi-thi%E1%BB%87u)
    - [Vấn đề](#v%E1%BA%A5n-%C4%91%E1%BB%81)
    - [Giải pháp](#gi%E1%BA%A3i-ph%C3%A1p)
    - [Trạng thái triển khai hiện tại](#tr%E1%BA%A1ng-th%C3%A1i-tri%E1%BB%83n-khai-hi%E1%BB%87n-t%E1%BA%A1i)
- [Kiến trúc](#ki%E1%BA%BFn-tr%C3%BAc)
    - [Tổng quan kiến trúc](#t%E1%BB%95ng-quan-ki%E1%BA%BFn-tr%C3%BAc)
    - [Sơ đồ lớp](#s%C6%A1-%C4%91%E1%BB%93-l%E1%BB%9Bp)
    - [Sơ đồ phụ thuộc](#s%C6%A1-%C4%91%E1%BB%93-ph%E1%BB%A5-thu%E1%BB%99c-dependency)
- [Luồng xử lý](#lu%E1%BB%93ng-x%E1%BB%AD-l%C3%BD)
    - [Xử lý trực tiếp](#1-x%E1%BB%AD-l%C3%BD-tr%E1%BB%B1c-ti%E1%BA%BFp-direct-handle)
    - [Luồng Publisher](#2-lu%E1%BB%93ng-publisher-fire--forget)
    - [Luồng Consumer](#3-lu%E1%BB%93ng-consumer)
    - [Cách consumer xác định handler](#4-c%C3%A1ch-consumer-x%C3%A1c-%C4%91%E1%BB%8Bnh-handler-v%C3%A0-d%E1%BB%AF-li%E1%BB%87u-truy%E1%BB%81n-v%C3%A0o)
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
    - [AvatarUploadJob](#avataruploadjob)
    - [AvatarUploadJobHandler](#avataruploadjobhandler)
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

- Upload avatar (encode WebP + upload Supabase + cập nhật DB)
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

### Trạng thái triển khai hiện tại

> **Ghi chú quan trọng:** tài liệu mô tả đúng **code hiện tại**. Một số loại job được nhắc đến trong thiết kế gốc (`EmailJob`, `VideoProcessingJob`) **chưa được triển khai**. Loại job duy nhất đang chạy thực tế là `AvatarUploadJob` / `AvatarUploadJobHandler` (upload avatar ngầm). Enum `JobType` hiện có 2 giá trị: `Email` (dự kiến, chưa có code) và `AvatarUpload` (đã triển khai).

---

## Kiến trúc

### Tổng quan kiến trúc

Hệ thống **không dùng framework ngoài** (không Hangfire/RabbitMQ/MassTransit/Kafka — đã verify toàn bộ 8 `.csproj`). Đây là job pipeline tự build, chạy in-process dựa trên:

| Thành phần | Cơ chế                                                                                              |
| ---------- | --------------------------------------------------------------------------------------------------- |
| Queue      | `System.Threading.Channels.Channel<JobItem>` — bounded 1000, `FullMode.Wait` (`JobBuffer.cs:12-19`) |
| Consumer   | `JobConsumerService : BackgroundService` — 4 vòng lặp song song (`JobConsumerService.cs:11`)        |
| Handler    | `IJobHandler<TJob>` generic + resolution bằng reflection                                            |
| Progress   | `ConcurrentDictionary` trong memory, auto-cleanup 2 phút (`JobProgressTracker.cs:10-11`)            |

Toàn bộ nằm gọn trong `Presentation.Common/Jobs` (contracts) + `Presentation.Services/Jobs` (impl) + wiring ở `Program.cs:138-143` và `ServicesModule.cs`.

### Sơ đồ lớp

```
Presentation.Common.Constants
│
├── JobType (enum)         ← Email (dự kiến), AvatarUpload (đã triển khai)
├── JobProgressStatus (enum) ← Pending, Processing, Completed, Failed
│
Presentation.Common.Jobs
│
├── JobBase (abstract record)  ← Id, CreatedAt, CorrelationId, Priority, Metadata
├── JobResult (record)         ← Success, ErrorMessage, JobId + Ok() / Fail()
├── JobItem (class)            ← Job, JobId, CreatedAt, RetryCount, MaxRetries
│
├── IJobHandler<TJob>          ← JobType + HandleAsync(TJob, ct) → Task<JobResult>
├── IJobPublisher              ← PublishAsync(JobBase, ct) → Task<string>
├── IJobProgressTracker        ← Track / MarkProcessing / MarkCompleted / MarkFailed / GetProgress
│
├── JobProgressInfo (class)    ← JobId, JobType, Status, CreatedAt, CompletedAt, ErrorMessage
│
└── Job/AvatarUploadJob (record) ← UserId, FileBytes, ContentType, Extension, OldAvatarUrl

Presentation.Services.Jobs
│
├── JobBuffer (sealed, singleton)    ← Channel<JobItem> (bounded 1000)
├── JobPublisher (class)             ← IJobPublisher implementation
├── JobConsumerService (BackgroundService) ← 4 consumers, resolve handler via reflection
├── JobProgressTracker (sealed, singleton) ← ConcurrentDictionary + Timer cleanup 2 phút
│
└── Handlers/AvatarUploadJobHandler  ← IJobHandler<AvatarUploadJob>
```

### Sơ đồ phụ thuộc

```
Presentation.SystemManagement.API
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
Presentation.Models     ←─── ApplicationUser, SupabaseConfiguration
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
┌──────────┐    HandleAsync()    ┌──────────────────────────┐
│ Service  │ ──────────────────→ │ AvatarUploadJobHandler   │
│ (bất kỳ) │                     │                          │
│          │ ←────────────────── │                          │
└──────────┘   Trả về JobResult  └──────────────────────────┘
```

Dùng khi cần kết quả ngay (OTP, xác nhận). **Lưu ý:** hiện tại hệ thống dùng đường này ít, luồng chính là Publisher-Consumer bên dưới.

### 2. Luồng Publisher (Fire & Forget)

Khi client gọi API upload avatar, controller **không xử lý ảnh đồng bộ** mà gói dữ liệu vào `AvatarUploadJob` rồi đẩy vào queue, trả về `JobId` ngay lập tức.

```
ProfileController.Avatar() [ProfileController.cs:96-136]
   │  userId, IFormFile
   │  _imageProcessingUtil.ProcessToWebPAsync() → (fileBytes, contentType, extension)
   │
   ▼
new AvatarUploadJob { UserId, FileBytes, ContentType, Extension, OldAvatarUrl, CorrelationId }
   │
   ▼
IJobPublisher.PublishAsync(job)  →  JobPublisher [JobPublisher.cs:22-42]
   │  1. Bọc job trong JobItem (JobId mới, RetryCount=0, MaxRetries=3)
   │  2. _buffer.Writer.WriteAsync(item)   ← ghi vào Channel (block nếu đầy — back-pressure)
   │  3. _progressTracker.Track(item.JobId, job.GetType().Name)  → status Pending
   │
   ▼
return jobId  → API trả ngay { JobId, Message } (fire-and-forget)
```

**Điểm mấu chốt:** Job gửi lên là **object thật** (không serialize) — `FileBytes` là `byte[]` WebP đang nằm nguyên trong RAM. Điều này tiện cho xử lý nhưng cũng là rủi ro bộ nhớ khi queue đầy (1000 job × ảnh lớn) và khi app restart (mất toàn bộ job chưa xử lý).

### 3. Luồng Consumer

`JobConsumerService` chạy nền suốt vòng đời app, đọc job từ queue và xử lý bằng 4 consumer song song.

```
JobConsumerService.ExecuteAsync [JobConsumerService.cs:30-42]
   │  khởi động 4 task ConsumeLoopAsync (DegreeOfParallelism = 4)
   ▼
ConsumeLoopAsync(consumerId, ct) [JobConsumerService.cs:44-62]
   │  await foreach (item in _buffer.Reader.ReadAllAsync(ct))
   │     using var scope = _scopeFactory.CreateScope();   ← 1 scope DI / 1 job
   │     ProcessJobAsync(consumerId, item, scope.ServiceProvider, ct)
   ▼
ProcessJobAsync [JobConsumerService.cs:64-127]
   │  1. _progressTracker.MarkProcessing(item.JobId)
   │  2. Xác định handler  (xem phần dưới)
   │  3. handler.HandleAsync(item.Job, ct)
   │
   ├─ result.Success == true      → MarkCompleted
   ├─ result.Success == false:
   │     RetryCount < MaxRetries  → item.RetryCount++; viết LẠI vào buffer (không delay)
   │     ngược lại                → MarkFailed("Exhausted retries")
   └─ exception                   → MarkFailed(inner catch)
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
| DI scope          | Mới tạo cho từng job — không leak scope           |

### 4. Cách consumer xác định handler và dữ liệu truyền vào

Đây là phần trả lời câu hỏi: **consumer làm sao biết job thuộc handler nào và truyền dữ liệu gì vào handler?**

Trích trực tiếp từ `JobConsumerService.ProcessJobAsync` — `JobConsumerService.cs:70-91`:

```csharp
// (1) Lấy CLR type của job — ví dụ AvatarUploadJob
var jobType = item.Job.GetType();

// (2) Ghép generic: IJobHandler<AvatarUploadJob>
var handlerType = typeof(IJobHandler<>).MakeGenericType(jobType);

// (3) Resolve từ DI (scope mới mỗi job) — Autofac đã scan đăng ký tự động
var handler = provider.GetRequiredService(handlerType);

// (4) Reflection gọi HandleAsync(job, ct)
var handleAsync = handlerType.GetMethod(
    nameof(IJobHandler<JobBase>.HandleAsync),
    new[] { jobType, typeof(CancellationToken) });

var task = (Task<JobResult>)handleAsync.Invoke(handler, [item.Job, ct]);
var result = await task;
```

**Cơ chế hoạt động — 4 bước:**

1. **Lấy CLR type thật của job** bằng `item.Job.GetType()`. Consumer không cần biết trước có bao nhiêu loại job — cứ nhận object là tự phát hiện.
2. **Ghép interface generic** `IJobHandler<>` với type đó để có đúng hợp đồng, ví dụ `IJobHandler<AvatarUploadJob>`.
3. **Resolve handler từ DI**: mỗi job dùng một scope mới (`_scopeFactory.CreateScope()`), Autofac đã tự đăng ký sẵn handler thông qua assembly scan nên `GetRequiredService` luôn tìm được handler tương ứng.
4. **Reflection gọi `HandleAsync`** với 2 tham số: **chính object job** (`item.Job`) và `CancellationToken`.

**Các điểm quan trọng:**

- **Dispatch theo CLR type**, chứ **không** theo enum `JobType`. Property `IJobHandler.JobType` (vd `AvatarUploadJobHandler.cs:20`) chỉ mang tính **thông tin/định danh**, không được dùng để routing.
- **Dữ liệu truyền vào handler chính là chính object job** (`item.Job` cast về `TJob`). Ví dụ handler `AvatarUploadJobHandler.HandleAsync(AvatarUploadJob job, ...)` nhận thẳng `job.UserId`, `job.FileBytes`, `job.ContentType`, `job.Extension`, `job.OldAvatarUrl` (`AvatarUploadJobHandler.cs:34-59`) — không cần map thủ công.
- **Đăng ký handler không cần code tay**: `ServicesModule.cs` scan toàn bộ `Presentation.Services` với `.AsImplementedInterfaces()` → `AvatarUploadJobHandler` tự đăng ký thành `IJobHandler<AvatarUploadJob>`.
- **Muốn thêm job mới**: chỉ cần tạo `record XxxJob : JobBase` + class `XxxJobHandler : IJobHandler<XxxJob>` — consumer tự nhặt được, **không cần sửa consumer**.

---

## Các thành phần

### Presentation.Common.Constants

| File                 | Kiểu           | Vai trò                                                                                       |
| -------------------- | -------------- | --------------------------------------------------------------------------------------------- |
| `GeneralConstant.cs` | `enum`         | `JobType` (Email, AvatarUpload), `JobProgressStatus` (Pending, Processing, Completed, Failed) |
| `EnumExtension.cs`   | `static class` | `JobTypeExtensions.ToJobTypeName()`                                                           |

### Presentation.Common.Jobs

| File                     | Kiểu              | Vai trò                                                                     |
| ------------------------ | ----------------- | --------------------------------------------------------------------------- |
| `JobBase.cs`             | `abstract record` | Base cho tất cả job models                                                  |
| `JobResult.cs`           | `record`          | Kết quả xử lý — `Ok()` / `Fail()`                                           |
| `JobItem.cs`             | `class`           | Payload trong queue: job + retry metadata                                   |
| `IJobHandler.cs`         | `interface`       | Generic contract — `JobType` + `HandleAsync(TJob)` → `Task<JobResult>`      |
| `IJobPublisher.cs`       | `interface`       | Enqueue job vào pipeline — trả về `JobId`                                   |
| `IJobProgressTracker.cs` | `interface`       | Track tiến độ job trong RAM                                                 |
| `JobProgressInfo.cs`     | `class`           | Thông tin job: JobId, JobType, Status, CreatedAt, CompletedAt, ErrorMessage |
| `Job/AvatarUploadJob.cs` | `record`          | Job model cho upload avatar ngầm                                            |

### Presentation.Services.Jobs

| File                                 | Kiểu                       | Vai trò                                                                               |
| ------------------------------------ | -------------------------- | ------------------------------------------------------------------------------------- |
| `JobBuffer.cs`                       | `sealed class` (singleton) | Queue in-memory (`Channel<JobItem>`, bounded 1000)                                    |
| `JobPublisher.cs`                    | `class`                    | Implementation — ghi `JobItem` vào `JobBuffer` + Track tiến độ                        |
| `JobConsumerService.cs`              | `BackgroundService`        | Đa luồng (4 consumer) — đọc queue → resolve handler → xử lý → retry + Track lifecycle |
| `JobProgressTracker.cs`              | `sealed class` (singleton) | `ConcurrentDictionary` + Timer cleanup 30s, xoá Completed/Failed sau 2 phút           |
| `Handlers/AvatarUploadJobHandler.cs` | `class`                    | Handler upload avatar — `IJobHandler<AvatarUploadJob>`                                |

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
            // 2. Resolve handler via reflection (xem mục "Cách consumer xác định handler")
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

### AvatarUploadJob

```csharp
// Presentation.Common/Jobs/Job/AvatarUploadJob.cs
namespace Presentation.Common.Jobs.Job;

public record AvatarUploadJob : JobBase
{
    public required string UserId { get; init; }
    public required byte[] FileBytes { get; init; }
    public required string ContentType { get; init; }
    public required string Extension { get; init; }
    public string? OldAvatarUrl { get; init; }
}
```

> **Lưu ý về bộ nhớ:** `FileBytes` là `byte[]` giữ nguyên trong RAM suốt vòng đời job (từ publish, chờ queue, xử lý đến retry). Với queue bounded 1000, cần cân nhắc đổi sang mang `FilePath`/`Url` thay vì nội dung file khi tải cao.

### AvatarUploadJobHandler

```csharp
// Presentation.Services/Jobs/Handlers/AvatarUploadJobHandler.cs
namespace Presentation.Services.Jobs.Handlers;

public class AvatarUploadJobHandler : IJobHandler<AvatarUploadJob>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ISupabaseService _supabaseService;
    private readonly IOptions<SupabaseConfiguration> _supabaseConfig;
    private readonly ILogger<AvatarUploadJobHandler> _logger;

    public JobType JobType => JobType.AvatarUpload;

    public AvatarUploadJobHandler(...) { ... }

    public async Task<JobResult> HandleAsync(
        AvatarUploadJob job,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // 1. Xóa avatar cũ (nếu có) trên Supabase
            if (!string.IsNullOrWhiteSpace(job.OldAvatarUrl))
            {
                await _supabaseService.DeleteFileAsync(
                    job.OldAvatarUrl, cancellationToken);
            }

            // 2. Upload ảnh WebP mới lên Supabase Storage
            var folderPath =
                $"{_supabaseConfig.Value.UserAssetUrl}/" +
                $"{_supabaseConfig.Value.BaseImage}/avatars";

            var supabasePath = await _supabaseService.UploadProcessedFileAsync(
                job.FileBytes, job.ContentType, job.Extension, folderPath,
                cancellationToken);

            var newAvatarUrl = _supabaseService.GetPublicUrl(supabasePath);

            // 3. Cập nhật AvatarUrl trong DB
            var user = await _userManager.FindByIdAsync(job.UserId);
            if (user != null)
            {
                user.AvatarUrl = newAvatarUrl;
                user.UpdatedAt = DateTime.UtcNow;

                var updateResult = await _userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                    return JobResult.Fail("Failed to update DB", job.Id);
            }
            else
            {
                return JobResult.Fail("User not found in database", job.Id);
            }

            return JobResult.Ok(job.Id);
        }
        catch (OperationCanceledException)
        {
            return JobResult.Fail("Operation was cancelled", job.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Lỗi tiến trình upload avatar ngầm cho User {UserId}", job.UserId);
            return JobResult.Fail(ex.Message, job.Id);
        }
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
public class ProfileService
{
    private readonly IJobHandler<AvatarUploadJob> _avatarHandler;

    public ProfileService(IJobHandler<AvatarUploadJob> avatarHandler)
    {
        _avatarHandler = avatarHandler;
    }

    public async Task<JobResult> HandleAvatarAsync(string userId, byte[] fileBytes)
    {
        var result = await _avatarHandler.HandleAsync(new AvatarUploadJob
        {
            UserId = userId,
            FileBytes = fileBytes,
            ContentType = "image/webp",
            Extension = "webp"
        });

        return result; // Success / Fail
    }
}
```

### Publisher-Consumer (Fire & Forget)

Đây là **cách đang dùng thực tế** trong `ProfileController.Avatar()`:

```csharp
[HttpPut("{userId}/avatar")]
public async Task<IActionResult> Avatar(
    string userId, IFormFile file, CancellationToken cancellationToken)
{
    var (fileBytes, contentType, extension) =
        await _imageProcessingUtil.ProcessToWebPAsync(file);

    var job = new AvatarUploadJob
    {
        UserId = userId,
        FileBytes = fileBytes,
        ContentType = contentType,
        Extension = extension,
        OldAvatarUrl = user.AvatarUrl,
        CorrelationId = Guid.NewGuid().ToString()
    };

    var jobId = await _jobPublisher.PublishAsync(job, cancellationToken);

    return Ok(new
    {
        JobId = jobId,
        Message = "Avatar upload is processing in the background."
    });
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

> **Lưu ý:** endpoint này **chưa tồn tại trong code hiện tại** — `IJobProgressTracker.GetProgress()` đã có nhưng chưa có API nào gọi. Đây là đoạn ví dụ để triển khai khi cần polling trạng thái job.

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
        // Scan tất cả class trong Presentation.Services,
        // trừ JobProgressTracker và JobConsumerService
        builder.RegisterAssemblyTypes(Assembly.Load("Presentation.Services"))
            .Except<JobProgressTracker>()
            .Except<JobConsumerService>()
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

🔴 **Quan trọng — bài học về trùng lặp đăng ký:**

1. **`JobProgressTracker`** bị exclude khỏi assembly scan vì scan sẽ đăng ký nó với `InstancePerLifetimeScope`, nhưng tracker cần là `Singleton` (dùng chung toàn app). `.Except<T>()` loại bỏ khỏi batch scan, sau đó đăng ký thủ công với `.SingleInstance()`.

2. **`JobConsumerService` cũng phải bị exclude.** Vì `BackgroundService` implement `IHostedService`, assembly scan với `.AsImplementedInterfaces()` sẽ **tự đăng ký** `JobConsumerService` thành `IHostedService` — trùng với `AddHostedService<JobConsumerService>()` ở `Program.cs`. Kết quả: `HostedServiceExecutor` resolve **2 instance** và chạy **8 consumer thay vì 4** (log startup thấy dòng `"Job consumer started | parallelism: 4"` xuất hiện **2 lần**). `.Except<JobConsumerService>()` đảm bảo chỉ còn `AddHostedService` là nguồn đăng ký duy nhất.

3. **Quy tắc chung:** bất kỳ `BackgroundService` nào trong assembly bị scan bằng `.AsImplementedInterfaces()` đều phải thêm vào danh sách `.Except<T>()`, hoặc đặt nó trong assembly không bị scan.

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
    AvatarUpload,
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

**Bước 4 (bắt buộc nếu job model mới không trùng loại đã có):** kiểm tra lại enum `JobType` — nếu handler không dùng `JobType` để định danh, bước 2 là **tuỳ chọn** vì consumer dispatch theo CLR type, không theo enum.

**Kết quả:** Không cần:

- Đăng ký DI thủ công (Autofac scan tự động)
- Sửa consumer (`JobConsumerService`) — đã generic hoá sẵn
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

1. **Inject generic handler, không inject implementation cụ thể** — `IJobHandler<AvatarUploadJob>` thay vì `AvatarUploadJobHandler`.
2. **Dùng `CorrelationId`** để trace một nghiệp vụ xuyên suốt nhiều job.
3. **Không throw exception từ handler** — luôn return `JobResult.Fail()`.
4. **Dùng `JobResult.Ok/Fail` static factory**.
5. **Config riêng từng handler** dùng Options pattern.
6. **Thêm `JobType` enum value** trong `Presentation.Common.Constants.GeneralConstant` mỗi khi có loại job mới (nếu cần định danh).

### Publisher-Consumer

7. **Dùng Publish khi không cần đợi kết quả** — trả response nhanh.
8. **Dùng Handle trực tiếp khi cần kết quả ngay** — OTP, xác nhận.
9. **Không inject `JobBuffer`** vào service layer — luôn qua `IJobPublisher`.
10. **Log JobId** khi publish — trace được toàn bộ vòng đời job.
11. **Tránh giữ `byte[]` lớn trong job** — cân nhắc dùng file path thay nội dung file.

### Progress Tracking

12. **Không query DB để check job status** — dùng `JobProgressTracker.GetProgress(jobId)`.
13. **Job tự động cleanup sau 2 phút** ở trạng thái `Completed`/`Failed`.
14. **Duration trong RAM ngắn** — chỉ dùng cho polling real-time, không dùng cho audit.
15. **Inject `JobProgressTracker` (concrete class)** ở nơi cần tra cứu, không inject interface trừ khi singleton scope.

### DI Registration

16. **Mọi `BackgroundService` trong assembly bị scan đều phải `.Except<T>()`** — tránh trùng lặp với `AddHostedService` (8 consumer thay vì 4).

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
└── Job/
    └── AvatarUploadJob.cs  ← Job upload avatar (đã triển khai)

Presentation.Services/Jobs/
├── JobBuffer.cs            ← Singleton queue (Channel<JobItem>)
├── JobPublisher.cs         ← Implementation enqueue + Track
├── JobConsumerService.cs   ← BackgroundService đa luồng + Track lifecycle
├── JobProgressTracker.cs   ← ConcurrentDictionary + auto-cleanup
└── Handlers/
    └── AvatarUploadJobHandler.cs ← IJobHandler<AvatarUploadJob>

Presentation.Extensions/AutofacDependencies/
└── ServicesModule.cs       ← Register tracker/consumer as Singleton
                              (cả hai đều excluded khỏi scan)

Presentation.SystemManagement.API/
└── Program.cs              ← Register JobBuffer + JobConsumerService
```

### Khi thêm job mới

```
1. Thêm enum value vào GeneralConstant.cs (JobType) — tuỳ chọn nếu không cần định danh
2. Tạo job model record trong Presentation.Common/Jobs/{Domain}/
3. Tạo handler class implement IJobHandler<TJob> trong Services/Jobs/Handlers/
4. (Không cần sửa Program.cs, DI registration, hay JobConsumerService)
```

### Quy tắc vàng

- `JobBase` là abstract record — các job model phải extends và cũng là record.
- `JobResult` dùng static factory `Ok()` / `Fail()`.
- Luôn log `Information` khi thành công, `Error` khi thất bại.
- Luôn catch exception và return `JobResult.Fail()`, không throw ra ngoài.
- `JobType` enum ở `Constants`, không ở `Jobs`.
- `JobProgressTracker` là Singleton — inject concrete class, không inject interface (trừ khi cùng Singleton scope).
- Dispatch handler theo **CLR type** của job, không theo enum `JobType`.
