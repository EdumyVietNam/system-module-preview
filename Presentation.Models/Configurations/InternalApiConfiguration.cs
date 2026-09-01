namespace Presentation.Models.Configurations;

/// <summary>
/// Cau hinh cho Internal API - dung de xac thuc cac goi noi bo giua cac Module.
/// Duoc bind tu phan "InternalApi" trong appsettings.json.
/// </summary>
public class InternalApiConfiguration
{
    /// <summary>Token xac thuc cho Internal API. Cac Business Module phai gui header X-Internal-Token voi gia tri nay.</summary>
    public string Token { get; set; } = string.Empty;
}
