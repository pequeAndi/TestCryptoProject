namespace BHS.BlockCypher.Configuration;

public class BlockCypherOptions
{
    public const string SectionName = "BlockCypher";
    
    public string BaseUrl { get; set; } = "https://api.blockcypher.com/v1";
    public string Token { get; set; } = string.Empty;
    public string Network { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 30;
    public int MaxRetryAttempts { get; set; } = 3;
    public int RetryDelaySeconds { get; set; } = 2;
    
    public Dictionary<string, string> NetworkUrls { get; set; } = new()
    {
        { "Bitcoin", "btc/main" },
        { "Ethereum", "eth/main" },
        { "Litecoin", "ltc/main" },
        { "Dash", "dash/main" }
    };
}
