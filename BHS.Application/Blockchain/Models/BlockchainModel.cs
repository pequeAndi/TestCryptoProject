using BHS.Application.Blockchain.Models;
using BHS.Domain.Enums;

namespace BHS.Application.BlockCypher.Models;

public class BlockchainModel
{
    public string Name { get; set; } = string.Empty;
    public int Height { get; set; }
    public string Hash { get; set; } = string.Empty;
    public DateTime Time { get; set; }
    public string LatestUrl { get; set; } = string.Empty;
    public string PreviousHash { get; set; } = string.Empty;
    public string PreviousUrl { get; set; } = string.Empty;
    public int PeerCount { get; set; }
    public int UnconfirmedCount { get; set; }
    public long HighFeePerKb { get; set; }
    public long MediumFeePerKb { get; set; }
    public long LowFeePerKb { get; set; }
    public int LastForkHeight { get; set; }
    public string LastForkHash { get; set; } = string.Empty;
    
    public BlockModel LatestBlock { get; set; } = new();
}
