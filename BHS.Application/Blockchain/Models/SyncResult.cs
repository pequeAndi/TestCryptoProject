using BHS.Domain.Enums;

namespace BHS.Application.BlockCypher.Models;

public class SyncResult
{
    public BlockchainType BlockchainType { get; set; }
    public bool Success { get; set; }
    public int BlocksAdded { get; set; }
    public int TransactionsAdded { get; set; }
    public DateTime StartTime { get; set; }
    public TimeSpan Duration { get; set; }
    public List<string> Errors { get; set; } = new();
}