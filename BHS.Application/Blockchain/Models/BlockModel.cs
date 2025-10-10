using BHS.Application.BlockCypher.Models;
using BHS.Domain.Enums;

namespace BHS.Application.Blockchain.Models;

public class BlockModel
{
    public Guid Id { get; set; }
    public BlockchainType BlockchainType { get; set; }
    public string Hash { get; set; } = string.Empty;
    public int Height { get; set; }
    public string? PreviousBlockHash { get; set; }
    public DateTime Timestamp { get; set; }
    public string MerkleRoot { get; set; } = string.Empty;
    public long Nonce { get; set; }
    public int TransactionCount { get; set; }
    public long Size { get; set; }
    public long Version { get; set; }
    public string Bits { get; set; } = string.Empty;
    public decimal TotalFees { get; set; }
    public string[] TransactionIds { get; set; } = [];
    public string NextTransactionIds { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    
    public virtual BlockModel? PreviousBlock { get; set; }
    public virtual ICollection<BlockModel> NextBlocks { get; set; } = new List<BlockModel>();
    public virtual ICollection<TransactionModel> Transactions { get; set; } = new List<TransactionModel>();
}