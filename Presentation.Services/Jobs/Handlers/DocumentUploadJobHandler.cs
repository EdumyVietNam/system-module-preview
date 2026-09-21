using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Presentation.Common.Constants;
using Presentation.Common.Interfaces;
using Presentation.Common.Jobs;
using Presentation.Common.Jobs.Job;
using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Models.Configurations;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Jobs.Handlers
{
    public class DocumentUploadJobHandler : IJobHandler<DocumentUploadJob>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _dbContext;
        private readonly ICatInstructorApplicationRequirementService _requirementService;
        private readonly ISupabaseService _supabaseService;
        private readonly IImageProcessingUtil _imageProcessingUtil;
        private readonly IOptions<SupabaseConfiguration> _supabaseConfig;
        private readonly ILogger<DocumentUploadJobHandler> _logger;

        public JobType JobType => JobType.DocumentUpload;

        public DocumentUploadJobHandler(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext dbContext,
            ICatInstructorApplicationRequirementService requirementService,
            ISupabaseService supabaseService,
            IImageProcessingUtil imageProcessingUtil,
            IOptions<SupabaseConfiguration> supabaseConfig,
            ILogger<DocumentUploadJobHandler> logger)
        {
            _userManager = userManager;
            _dbContext = dbContext;
            _requirementService = requirementService;
            _supabaseService = supabaseService;
            _imageProcessingUtil = imageProcessingUtil;
            _supabaseConfig = supabaseConfig;
            _logger = logger;
        }

        public async Task<JobResult> HandleAsync(DocumentUploadJob job, CancellationToken cancellationToken = default)
        {
            string? uploadedPath = null;
            var committed = false;
            try
            {
                _logger.LogInformation("Bắt đầu xử lý upload tài liệu ngầm cho User {UserId}", job.UserId);

                var user = await _userManager.FindByIdAsync(job.UserId);
                if (user == null)
                {
                    return JobResult.Fail("User not found in database", job.Id);
                }

                var requirement = _requirementService.Get(x => x.Id == job.ApplicationTypeId);
                if (requirement == null || requirement.Status != GeneralStatus.Active)
                {
                    return JobResult.Fail("Application requirement no longer valid", job.Id);
                }

                byte[] fileBytes = job.FileBytes;
                var contentType = job.ContentType;
                var extension = job.Extension;

                if (contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        using var stream = new MemoryStream(job.FileBytes, writable: false);
                        var formFile = new FormFile(stream, 0, job.FileBytes.Length, "file", job.OriginalFileName)
                        {
                            Headers = new HeaderDictionary(),
                            ContentType = job.ContentType
                        };

                        if (_imageProcessingUtil.IsImageFile(formFile))
                        {
                            var processed = await _imageProcessingUtil.ProcessToWebPAsync(formFile);
                            fileBytes = processed.FileData;
                            contentType = processed.ContentType;
                            extension = processed.Extension;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Không thể nén ảnh tài liệu của User {UserId}, dùng file gốc", job.UserId);
                    }
                }

                var folderPath = $"{_supabaseConfig.Value.UserAssetUrl}/{job.UserId}/personal";
                uploadedPath = await _supabaseService.UploadProcessedFileAsync(
                    fileBytes,
                    contentType,
                    extension,
                    folderPath,
                    cancellationToken);
                var uploadedUrl = _supabaseService.GetPublicUrl(uploadedPath);
                if (string.IsNullOrWhiteSpace(uploadedUrl))
                {
                    throw new InvalidOperationException("Could not create public URL for uploaded document");
                }

                await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
                // Serialize uploads for one user/category across all worker instances.
                await _dbContext.Database.ExecuteSqlInterpolatedAsync(
                    $"SELECT pg_advisory_xact_lock(hashtext({job.UserId}), {job.ApplicationTypeId})",
                    cancellationToken);

                var activeDocuments = await _dbContext.UserDocuments
                    .Where(x => x.UserId == job.UserId
                        && x.ApplicationTypeId == job.ApplicationTypeId
                        && x.Status == GeneralStatus.Active)
                    .OrderByDescending(x => x.UploadedAt)
                    .ThenByDescending(x => x.Id)
                    .ToListAsync(cancellationToken);
                var previousPaths = activeDocuments
                    .Select(x => x.FileUrl)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct()
                    .ToList();

                var entity = activeDocuments.FirstOrDefault();
                if (entity == null)
                {
                    entity = new UserDocument
                    {
                        UserId = job.UserId,
                        ApplicationTypeId = job.ApplicationTypeId,
                        Status = GeneralStatus.Active,
                        CreatedBy = string.IsNullOrWhiteSpace(job.UploadedBy) ? job.UserId : job.UploadedBy
                    };
                    _dbContext.UserDocuments.Add(entity);
                }

                entity.FileUrl = uploadedUrl;
                entity.FileName = job.OriginalFileName;
                entity.UploadedAt = DateTime.UtcNow;
                foreach (var duplicate in activeDocuments.Skip(1))
                {
                    duplicate.Status = GeneralStatus.InActive;
                }

                await _dbContext.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
                committed = true;

                foreach (var previousPath in previousPaths.Where(x => x != uploadedUrl))
                {
                    await _supabaseService.DeleteFileAsync(previousPath!, cancellationToken);
                }

                _logger.LogInformation("Upload tài liệu ngầm thành công cho User {UserId}, DocumentId {DocumentId}", job.UserId, entity.Id);
                return JobResult.Ok(job.Id);
            }
            catch (OperationCanceledException)
            {
                return JobResult.Fail("Operation was cancelled", job.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi tiến trình upload tài liệu ngầm cho User {UserId}", job.UserId);
                return JobResult.Fail(ex.Message, job.Id);
            }
            finally
            {
                if (!committed && !string.IsNullOrWhiteSpace(uploadedPath))
                {
                    await _supabaseService.DeleteFileAsync(uploadedPath, CancellationToken.None);
                }
            }
        }
    }
}
