namespace BHS.Application.BlockCypher.WebHooks.Models;

public sealed class WebHookEventModel
{
    public string Id { get; set; } = string.Empty;
    public string Event { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string Token { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public int CallbackErrors { get; set; }
    public string? SignKey { get; set; }
}