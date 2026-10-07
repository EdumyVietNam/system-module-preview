namespace Presentation.Services.Initialization;

public sealed class BootstrapAdminOptions
{
    public const string SectionName = "BootstrapAdmin";

    public string Email { get; set; } = "admin@edumy.com";
    public string Password { get; set; } = string.Empty;
}
