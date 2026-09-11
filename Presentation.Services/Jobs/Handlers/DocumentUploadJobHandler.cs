using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Presentation.Common.Constants;
using Presentation.Common.Interfaces;
using Presentation.Common.Jobs;
using Presentation.Common.Jobs.Job;
using Presentation.Models;
using Presentation.Models.Configurations;
using Presentation.Repository;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Jobs.Handlers
{
    public class DocumentUploadJobHandler : IJobHandler<DocumentUploadJob>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IRepository<UserDocument> _documentRepository;
        private readonly IRepository<CAT_InstructorApplicationRequirement> _requirementRepository;
        private readonly ISupabaseService _supabaseService;
        private readonly IImageProcessingUtil _imageProcessingUtil;
        private readonly IOptions<SupabaseConfiguration> _supabaseConfig;
        private readonly ILogger<DocumentUploadJobHandler> _logger;

        public JobType JobType => JobType.DocumentUpload;

        public DocumentUploadJobHandler(
            UserManager<ApplicationUser> userManager,
            IRepository<UserDocument> documentRepository,
            IRepository<CAT_InstructorApplicationRequirement> requirementRepository,
            ISupabaseService supabaseService,
            IImageProcessingUtil imageProcessingUtil,
            IOptions<SupabaseConfiguration> supabaseConfig,
            ILogger<DocumentUploadJobHandler> logger)
        {
            _userManager = userManager;
            _documentRepository = documentRepository;
            _requirementRepository = requirementRepository;
            _supabaseService = supabaseService;
            _imageProcessingUtil = imageProcessingUtil;
            _supabaseConfig = supabaseConfig;
            _logger = logger;
        }

        public async Task<JobResult> HandleAsync(DocumentUploadJob job, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Bắt đầu xử lý upload tài liệu ngầm cho User {UserId}", job.UserId);

                var user = await _userManager.FindByIdAsync(job.UserId);
                if (user == null)
                {
                    return JobResult.Fail("User not found in database", job.Id);
                }

                var requirement = _requirementRepository
                    .GetMany(x => x.Id == job.ApplicationTypeId)
                    .FirstOrDefault();
                if (requirement == null || requirement.Status == GeneralStatus.Deleted)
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

                var folderPath = $"{_supabaseConfig.Value.UserAssetUrl}/{_supabaseConfig.Value.BaseFile}/user-documents/{job.UserId}";
                var supabasePath = await _supabaseService.UploadProcessedFileAsync(
                    fileBytes,
                    contentType,
                    extension,
                    folderPath,
                    cancellationToken);

                var entity = new UserDocument
                {
                    UserId = job.UserId,
                    ApplicationTypeId = job.ApplicationTypeId,
                    FileUrl = supabasePath,
                    FileName = job.OriginalFileName,
                    UploadedAt = DateTime.UtcNow,
                    Status = GeneralStatus.Active,
                    CreatedBy = string.IsNullOrWhiteSpace(job.UploadedBy) ? job.UserId : job.UploadedBy
                };

                _documentRepository.Add(entity);
                _documentRepository.SaveChanges();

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
        }
    }
}
