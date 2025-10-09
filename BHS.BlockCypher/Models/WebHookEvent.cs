using System.Text.Json.Serialization;

namespace BHS.BlockCypher.Models;

public class WebHookEvent
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("event")]
    public string Event { get; set; } = string.Empty;

    [JsonPropertyName("address")]
    public string? Address { get; set; }

    [JsonPropertyName("token")]
    public string Token { get; set; } = string.Empty;

    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    [JsonPropertyName("callback_errors")]
    public int CallbackErrors { get; set; }

    [JsonPropertyName("signkey")]
    public string? SignKey { get; set; }
}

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

public enum WebHookEventType
{
    UnconfirmedTx,
    NewBlock,
    ConfirmedTx
}

public static class WebHookEventTypes
{
    public const string UnconfirmedTx = "unconfirmed-tx";
    public const string NewBlock = "new-block";
    public const string ConfirmedTx = "confirmed-tx";
}
