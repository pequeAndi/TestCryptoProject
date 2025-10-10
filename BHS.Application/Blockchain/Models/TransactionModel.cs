using BHS.Application.Blockchain.Models;
using BHS.Domain.Entities;
using BHS.Domain.Entities.V2;
using BHS.Domain.Enums;

namespace BHS.Application.Blockchain.Models;

public class TransactionModel
{
    public Guid Id { get; set; }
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
    public DateTime CreatedAt { get; set; }
    
    public virtual BlockModel Block { get; set; } = null!;
    public virtual ICollection<TransactionInputModel> Inputs { get; set; } = new List<TransactionInputModel>();
    public virtual ICollection<TransactionOutputModel> Outputs { get; set; } = new List<TransactionOutputModel>();
}