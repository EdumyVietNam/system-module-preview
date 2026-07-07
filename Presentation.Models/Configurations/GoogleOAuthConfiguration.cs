public class GoogleOAuthConfiguration
{
    public const string SectionName = "GoogleOAuth";

    public GoogleOAuthClient Web { get; set; } = new();
    public GoogleOAuthClient Mobile { get; set; } = new();
}

public class GoogleOAuthClient
{
    public string ClientId { get; set; } = string.Empty;
    public string? ClientSecret { get; set; }

    public string TokenEndpoint { get; set; } = "https://oauth2.googleapis.com/token";
    public string UserInfoEndpoint { get; set; } = "https://www.googleapis.com/oauth2/v3/userinfo";
    public string PublicKeysEndpoint { get; set; } = "https://www.googleapis.com/oauth2/v3/certs";
}
