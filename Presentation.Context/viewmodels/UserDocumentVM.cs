using Presentation.Common.Constants;

namespace Presentation.Context.ViewModels
{
    public class UserDocumentVM
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public int ApplicationTypeId { get; set; }

        public string? ApplicationTypeName { get; set; }

        public string? FileName { get; set; }

        public string? FileUrl { get; set; }

        public string? FileViewUrl { get; set; }

        public DateTime UploadedAt { get; set; }

        public GeneralStatus Status { get; set; }
    }
}
