using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Presentation.Common.Constants;
using Presentation.Common.Jobs;
using Presentation.Common.Jobs.Job; 
using Presentation.Models;
using Presentation.Models.Configurations;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Jobs.Handlers
{
    public class AvatarUploadJobHandler : IJobHandler<AvatarUploadJob>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ISupabaseService _supabaseService;
        private readonly IOptions<SupabaseConfiguration> _supabaseConfig;
        private readonly ILogger<AvatarUploadJobHandler> _logger;

        public JobType JobType => JobType.AvatarUpload;

        public AvatarUploadJobHandler(
            UserManager<ApplicationUser> userManager,
            ISupabaseService supabaseService,
            IOptions<SupabaseConfiguration> supabaseConfig,
            ILogger<AvatarUploadJobHandler> logger)
        {
            _userManager = userManager;
            _supabaseService = supabaseService;
            _supabaseConfig = supabaseConfig;
            _logger = logger;
        }

        public async Task<JobResult> HandleAsync(AvatarUploadJob job, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Bắt đầu xử lý upload Avatar ngầm cho User {UserId}", job.UserId);

                if (!string.IsNullOrWhiteSpace(job.OldAvatarUrl))
                {
                    try 
                    {
                        await _supabaseService.DeleteFileAsync(job.OldAvatarUrl, cancellationToken);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Không thể xóa ảnh avatar cũ của User {UserId}", job.UserId);
                    }
                }


                var folderPath = $"{_supabaseConfig.Value.UserAssetUrl}/{_supabaseConfig.Value.BaseImage}/avatars";
                var supabasePath = await _supabaseService.UploadProcessedFileAsync(
                    job.FileBytes, 
                    job.ContentType, 
                    job.Extension, 
                    folderPath,
                    cancellationToken);

                var newAvatarUrl = _supabaseService.GetPublicUrl(supabasePath);


                var user = await _userManager.FindByIdAsync(job.UserId);
                if (user != null)
                {
                    user.AvatarUrl = newAvatarUrl;
                    user.UpdatedAt = DateTime.UtcNow;

                    var updateResult = await _userManager.UpdateAsync(user);
                    if (!updateResult.Succeeded)
                    {
                        var errors = string.Join(", ", updateResult.Errors.Select(e => e.Description));
                        return JobResult.Fail($"Failed to update DB: {errors}", job.Id);
                    }
                }
                else
                {
                    return JobResult.Fail("User not found in database", job.Id);
                }

                _logger.LogInformation("Upload avatar ngầm thành công cho User {UserId}", job.UserId);
                return JobResult.Ok(job.Id);
            }
            catch (OperationCanceledException)
            {
                return JobResult.Fail("Operation was cancelled", job.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi tiến trình upload avatar ngầm cho User {UserId}", job.UserId);
                return JobResult.Fail(ex.Message, job.Id);
            }
        }
    }
}