using BHS.Domain.Enums;

namespace BHS.WebAPI.Dtos;

public sealed class BlockDto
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
    public int Version { get; set; }
    public string Bits { get; set; } = string.Empty;
    public decimal TotalFees { get; set; }
    public DateTime CreatedAt { get; set; }
    public IEnumerable<TransactionDto> Transactions { get; init; } = [];
}
