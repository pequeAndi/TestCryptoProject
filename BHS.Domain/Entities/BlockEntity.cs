using BHS.Domain.Entities.V2;
using BHS.Domain.Enums;

namespace BHS.Domain.Entities;

public class BlockEntity: BaseEntity
{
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
    
    public virtual BlockEntity? PreviousBlock { get; set; }
    public virtual ICollection<BlockEntity> NextBlocks { get; set; } = new List<BlockEntity>();
    public virtual ICollection<TransactionEntity> Transactions { get; set; } = new List<TransactionEntity>();
}