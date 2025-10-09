using System.Transactions;
using BHS.Domain.Enums;

namespace BHS.Domain.Entities.V2;

public class BlockEntity: BaseEntity
{
    public BlockchainType BlockchainType { get; set; }
    public string Hash { get; set; } = string.Empty;
    public int Height { get; set; }
    public string PreviousBlockHash { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string MerkleRoot { get; set; } = string.Empty;
    public long Nonce { get; set; }
    public long Difficulty { get; set; }
    public int TransactionCount { get; set; }
    public long Size { get; set; }
    public long Version { get; set; }
    public string Bits { get; set; } = string.Empty;
    public decimal TotalFees { get; set; }
    public decimal TotalSent { get; set; }
    public decimal TotalReceived { get; set; }
    public decimal Balance { get; set; }
    
    public virtual ICollection<TransactionEntity> Transactions { get; set; } = new List<TransactionEntity>();
}