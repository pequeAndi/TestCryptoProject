namespace BHS.Application.BlockCypher.WebHooks.Options;

public sealed class WebHookOptions
{
    public const string SectionName = "WebHooks";

    public bool IsActive { get; init; }
    public string BaseUrl { get; init; } = string.Empty;
    public string[] SupportedEvents { get; init; } = [];
    public bool AutoSetup { get; init; }
}