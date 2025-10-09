using BHS.Domain.Enums;

namespace BHS.Domain.Entities.V2;

public class TransactionEntity : BaseEntity
{
    public BlockchainType BlockchainType { get; set; }
    public string Hash { get; set; } = string.Empty;
    public Guid BlockId { get; set; }
    public DateTime Timestamp { get; set; }
    public decimal TotalInput { get; set; }
    public decimal TotalOutput { get; set; }
    public decimal Fee { get; set; }
    public int InputCount { get; set; }
    public int OutputCount { get; set; }
    public long Size { get; set; }
    public long Version { get; set; }
    public string LockTime { get; set; } = string.Empty;
    public bool Confirmed { get; set; }
    public int Confirmations { get; set; }
    public decimal Confidence { get; set; }
    public string ReceiveCount { get; set; } = string.Empty;
    public string ChangeAddress { get; set; } = string.Empty;
    public int BlockIndex { get; set; }
    public bool OptInRbf { get; set; }
    public string DoubleOf { get; set; } = string.Empty;
    public string DataProtocol { get; set; } = string.Empty;
    public string Hex { get; set; } = string.Empty;
    public string NextInputs { get; set; } = string.Empty;
    public string NextOutputs { get; set; } = string.Empty;

    public virtual BlockEntity Block { get; set; } = null!;
    public virtual ICollection<TransactionInputEntity> Inputs { get; set; } = new List<TransactionInputEntity>();
    public virtual ICollection<TransactionOutputEntity> Outputs { get; set; } = new List<TransactionOutputEntity>();
}