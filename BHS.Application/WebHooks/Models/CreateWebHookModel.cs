namespace BHS.Application.BlockCypher.WebHooks.Models;

public class CreateWebHookModel
{
    public string Event { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string Url { get; set; } = string.Empty;
    public string? SignKey { get; set; }
}