namespace Presentation.Models.Configurations
{
    public class JwtConfiguration
    {
        public const string SectionName = "Jwt";
        public string SecretKey { get; set; } = string.Empty;
        public string Issuer { get; set; } = "Edumy.AuthenticationModule";
        public string Audience { get; set; } = "Edumy.API";
        public int AccessTokenExpirationMinutes { get; set; } = 15;
        public int RefreshTokenExpirationDays { get; set; } = 7;
        public int ClockSkewMinutes { get; set; } = 5;
    }
}
