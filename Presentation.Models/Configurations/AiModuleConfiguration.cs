namespace Presentation.Models.Configurations;

/// <summary>
/// Runtime connection from SystemManagement to the local AIModule through a tunnel.
/// Values are supplied by environment-specific configuration or environment variables.
/// </summary>
public sealed class AiModuleConfiguration
{
    /// <summary>
    /// prefix để nginx routing
    /// </summary>
    public const string SectionName = "AiModule";
    /// <summary>
    /// Base URL of the AI module, local thì localhost/ lên production thì lấy của tunnel cloude flare
    /// </summary>
    public string BaseUrl { get; set; } = string.Empty;
    /// <summary>
    /// API key để xác thực request
    /// </summary>
    public string ServiceKey { get; set; } = string.Empty;
    /// <summary>
    /// Client ID để xác thực request
    /// </summary>
    public string? AccessClientId { get; set; }
    /// <summary>
    /// Client Secret để xác thực request
    /// </summary>
    public string? AccessClientSecret { get; set; }
    /// <summary>
    /// Timeout để xác thực request
    /// </summary>
    public int TimeoutSeconds { get; set; } = 120;
}
