using System.Text.Json.Serialization;

namespace BHS.BlockCypher.Responses;

public class BlockResponse
{
    [JsonPropertyName("hash")]
    public string Hash { get; set; } = string.Empty;
    
    [JsonPropertyName("height")]
    public int Height { get; set; }
    
    [JsonPropertyName("chain")]
    public string Chain { get; set; } = string.Empty;
    
    [JsonPropertyName("total")]
    public decimal Total { get; set; }
    
    [JsonPropertyName("fees")]
    public decimal Fees { get; set; }
    
    [JsonPropertyName("size")]
    public long Size { get; set; }
    
    [JsonPropertyName("vsize")]
    public long VSize { get; set; }
    
    [JsonPropertyName("ver")]
    public long Version { get; set; }
    
    [JsonPropertyName("time")]
    public DateTime Time { get; set; }
    
    [JsonPropertyName("received_time")]
    public DateTime ReceivedTime { get; set; }
    
    [JsonPropertyName("coinbase_addr")]
    public string CoinbaseAddress { get; set; } = string.Empty;
    
    [JsonPropertyName("relayed_by")]
    public string RelayedBy { get; set; } = string.Empty;
    
    [JsonPropertyName("bits")]
    public long Bits { get; set; }
    
    [JsonPropertyName("nonce")]
    public long Nonce { get; set; }
    
    [JsonPropertyName("n_tx")]
    public int TransactionCount { get; set; }
    
    [JsonPropertyName("prev_block")]
    public string PreviousBlock { get; set; } = string.Empty;
    
    [JsonPropertyName("mrkl_root")]
    public string MerkleRoot { get; set; } = string.Empty;
    
    [JsonPropertyName("txids")]
    public string[] TransactionIds { get; set; } = Array.Empty<string>();
    
    [JsonPropertyName("depth")]
    public int Depth { get; set; }
    
    [JsonPropertyName("prev_block_url")]
    public string PreviousBlockUrl { get; set; } = string.Empty;
    
    [JsonPropertyName("tx_url")]
    public string TransactionUrl { get; set; } = string.Empty;
    
    [JsonPropertyName("next_txids")]
    public string NextTransactionIds { get; set; } = string.Empty;
}