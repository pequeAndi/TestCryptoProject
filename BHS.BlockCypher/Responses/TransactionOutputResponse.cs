using System.Text.Json.Serialization;

namespace BHS.BlockCypher.Responses;

public class TransactionOutputResponse
{
    [JsonPropertyName("value")]
    public long Value { get; set; }
    
    [JsonPropertyName("script")]
    public string Script { get; set; } = string.Empty;
    
    [JsonPropertyName("spent_by")]
    public string SpentBy { get; set; } = string.Empty;
    
    [JsonPropertyName("addresses")]
    public string[] Addresses { get; set; } = [];
    
    [JsonPropertyName("script_type")]
    public string ScriptType { get; set; } = string.Empty;
    
    [JsonPropertyName("data_hex")]
    public string DataHex { get; set; } = string.Empty;
    
    [JsonPropertyName("data_string")]
    public string DataString { get; set; } = string.Empty;
}