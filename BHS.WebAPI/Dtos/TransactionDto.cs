using BHS.Domain.Enums;

namespace BHS.WebAPI.Dtos;

public sealed class TransactionDto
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
    public int Version { get; set; }
    public string LockTime { get; set; } = string.Empty;
    public bool Confirmed { get; set; }
    public int Confirmations { get; set; }
    public decimal Confidence { get; set; }
    public string ReceiveCount { get; set; } = string.Empty;
    public string ChangeAddress { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
