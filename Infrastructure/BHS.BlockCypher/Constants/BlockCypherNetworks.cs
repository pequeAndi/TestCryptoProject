namespace BHS.BlockCypher.Constants;

public static class BlockCypherNetworks
{
    public const string BitcoinMain = "btc/main";
    public const string BitcoinTest3 = "btc/test3";
    public const string EthereumMain = "eth/main";
    public const string LitecoinMain = "ltc/main";
    public const string DashMain = "dash/main";
    
    // Default network for development/testing
    public const string Default = BitcoinTest3; // Use testnet by default for safety
}
