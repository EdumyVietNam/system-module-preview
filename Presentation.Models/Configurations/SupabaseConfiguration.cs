namespace Presentation.Models.Configurations
{
    public class SupabaseConfiguration
    {
        public string Url { get; set; } = string.Empty;
        public string Key { get; set; } = string.Empty;
        public string BucketName { get; set; } = string.Empty;
        public string SystemAssetUrl { get; set; } = string.Empty;
        public string UserAssetUrl { get; set; } = string.Empty;
        public string BaseImage { get; set; } = string.Empty;
        public string BaseFile { get; set; } = string.Empty;
        public string BaseVideo { get; set; } = string.Empty;
        public long MaxDocumentBytes { get; set; } = 20L * 1024 * 1024;
    }
}