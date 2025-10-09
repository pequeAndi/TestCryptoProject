namespace BHS.BlockCypher.Constants;

public static class BlockCypherConstants
{
    public const string HttpClientName = "BlockCypher";
    public const string UserAgent = "BHS-Blockchain-History-Service/1.0";
    public const string AuthorizationHeader = "Authorization";
    public const string BearerPrefix = "Bearer ";
    
    public const int DefaultTimeoutSeconds = 30;
    public const int DefaultRetryCount = 3;
    public const int DefaultCircuitBreakerThreshold = 5;
    public const int DefaultCircuitBreakerDurationSeconds = 30;
}
