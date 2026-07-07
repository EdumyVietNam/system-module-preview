namespace Presentation.Models.Configurations
{
    public class SmtpConfiguration
    {
        public const string SectionName = "Smtp";
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; } = 587;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FromEmail { get; set; } = "noreply@edumy.com";
        public string FromName { get; set; } = "Edumy";
        public bool UseSsl { get; set; } = true;
        public bool EnableEmail { get; set; } = true;
    }
}
