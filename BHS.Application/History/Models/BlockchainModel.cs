using BHS.Domain.Enums;

namespace BHS.Application.History.Models;

public sealed class BlockchainModel
{
    public Guid Id { get; set; }
    public BlockchainType BlockchainType { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Height { get; set; }
    public string Hash { get; set; } = string.Empty;
    public DateTime Time { get; set; }
    public string LatestUrl { get; set; } = string.Empty;
    public string PreviousHash { get; set; } = string.Empty;
    public string PreviousUrl { get; set; } = string.Empty;
    public int PeerCount { get; set; }
    public int UnconfirmedCount { get; set; }
    public int HighGasPrice { get; set; }
    public int MediumGasPrice { get; set; }
    public int LowGasPrice { get; set; }
    public int HighPriorityFee { get; set; }
    public int MediumPriorityFee { get; set; }
    public int LowPriorityFee { get; set; }
    public int LastForkHeight { get; set; }
    public string LastForkHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}