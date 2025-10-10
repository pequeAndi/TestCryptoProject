using System.Text.Json.Serialization;

namespace BHS.BlockCypher.Models;

public class CreateWebHookRequest
{
    [JsonPropertyName("event")]
    public string Event { get; set; } = string.Empty;

    [JsonPropertyName("address")]
    public string? Address { get; set; }

    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    [JsonPropertyName("signkey")]
    public string? SignKey { get; set; }
}