using System.Text.Json.Serialization;
using BHS.BlockCypher.Responses;

namespace BHS.WebAPI.Dtos;

internal sealed class ExternalTransactionDto
{
    [JsonPropertyName("block_hash")]
    public string BlockHash { get; set; } = string.Empty;
    
    [JsonPropertyName("block_height")]
    public int BlockHeight { get; set; }
    
    [JsonPropertyName("hash")]
    public string Hash { get; set; } = string.Empty;
    
    [JsonPropertyName("addresses")]
    public string[] Addresses { get; set; } = [];
    
    [JsonPropertyName("total")]
    public decimal Total { get; set; }
    
    [JsonPropertyName("fees")]
    public decimal Fees { get; set; }
    
    [JsonPropertyName("size")]
    public long Size { get; set; }
    
    [JsonPropertyName("vsize")]
    public long VSize { get; set; }
    
    [JsonPropertyName("preference")]
    public string Preference { get; set; } = string.Empty;
    
    [JsonPropertyName("relayed_by")]
    public string RelayedBy { get; set; } = string.Empty;
    
    [JsonPropertyName("confirmed")]
    public DateTime? Confirmed { get; set; }
    
    [JsonPropertyName("received")]
    public DateTime? Received { get; set; }
    
    [JsonPropertyName("ver")]
    public int Version { get; set; }
    
    [JsonPropertyName("lock_time")]
    public long LockTime { get; set; }
    
    [JsonPropertyName("double_spend")]
    public bool DoubleSpend { get; set; }
    
    [JsonPropertyName("vin_sz")]
    public int InputCount { get; set; }
    
    [JsonPropertyName("vout_sz")]
    public int OutputCount { get; set; }
    
    [JsonPropertyName("confirmations")]
    public int Confirmations { get; set; }
    
    [JsonPropertyName("confidence")]
    public double Confidence { get; set; }
    
    [JsonPropertyName("receive_count")]
    public int ReceiveCount { get; set; }
    
    [JsonPropertyName("change_address")]
    public string ChangeAddress { get; set; } = string.Empty;
    
    [JsonPropertyName("block_index")]
    public int BlockIndex { get; set; }
    
    [JsonPropertyName("opt_in_rbf")]
    public bool OptInRbf { get; set; }
    
    [JsonPropertyName("double_of")]
    public string DoubleOf { get; set; } = string.Empty;
    
    [JsonPropertyName("data_protocol")]
    public string DataProtocol { get; set; } = string.Empty;
    
    [JsonPropertyName("hex")]
    public string Hex { get; set; } = string.Empty;
    
    [JsonPropertyName("next_inputs")]
    public string NextInputs { get; set; } = string.Empty;
    
    [JsonPropertyName("next_outputs")]
    public string NextOutputs { get; set; } = string.Empty;
    
    [JsonPropertyName("inputs")]
    public TransactionInputResponse[] Inputs { get; set; } = [];
    
    [JsonPropertyName("outputs")]
    public TransactionOutputResponse[] Outputs { get; set; } = [];
}