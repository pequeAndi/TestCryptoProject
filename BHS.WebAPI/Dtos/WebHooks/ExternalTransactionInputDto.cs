using System.Text.Json.Serialization;

namespace BHS.WebAPI.Dtos;

internal sealed class ExternalTransactionInputDto
{
    [JsonPropertyName("prev_hash")]
    public string PreviousHash { get; set; } = string.Empty;
    
    [JsonPropertyName("output_index")]
    public int OutputIndex { get; set; }
    
    [JsonPropertyName("script")]
    public string Script { get; set; } = string.Empty;
    
    [JsonPropertyName("output_value")]
    public long OutputValue { get; set; }
    
    [JsonPropertyName("sequence")]
    public long Sequence { get; set; }
    
    [JsonPropertyName("addresses")]
    public string[] Addresses { get; set; } = [];
    
    [JsonPropertyName("script_type")]
    public string ScriptType { get; set; } = string.Empty;
    
    [JsonPropertyName("age")]
    public int Age { get; set; }
    
    [JsonPropertyName("wallet_name")]
    public string WalletName { get; set; } = string.Empty;
    
    [JsonPropertyName("wallet_token")]
    public string WalletToken { get; set; } = string.Empty;
}