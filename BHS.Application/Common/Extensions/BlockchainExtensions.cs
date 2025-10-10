using BHS.Domain.Enums;

namespace BHS.Application.Common.Extensions;

public static class BlockchainExtensions
{
    public static BlockchainType GetTypeByChain(this string str)
    {
        return str switch
        {
            "DASH.main" => BlockchainType.Dash,
            "BTC.main" => BlockchainType.Bitcoin,
            "LTC.main" => BlockchainType.Litecoin,
            "ETH.main" => BlockchainType.Ethereum,
            _ => throw new ArgumentException($"{str} is not a valid blockchain type")
        };
    }
    
    public static string ToBlockCypherFormat(this BlockchainType blockchainType)
    {
        return blockchainType switch
        {
            BlockchainType.Dash => "DASH.main",
            BlockchainType.Bitcoin => "BTC.main",
            BlockchainType.Litecoin => "LTC.main",
            BlockchainType.Ethereum => "ETH.main",
            _ => throw new ArgumentException($"Unknown blockchain type: {blockchainType}")
        };
    }
}