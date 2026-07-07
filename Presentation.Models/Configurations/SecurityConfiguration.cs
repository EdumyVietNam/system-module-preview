namespace Presentation.Models.Configurations
{
    public class SecurityConfiguration
    {
        public const string SectionName = "Security";
        public int MaxFailedAccessAttempts { get; set; } = 5;
        public int DefaultLockoutMinutes { get; set; } = 15;
        public int EmailVerificationExpiryHours { get; set; } = 24;
        public int PasswordResetExpiryMinutes { get; set; } = 15;
        public bool RequireEmailVerification { get; set; } = true;
    }
}
