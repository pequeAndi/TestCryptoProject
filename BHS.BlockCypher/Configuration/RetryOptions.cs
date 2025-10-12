namespace BHS.BlockCypher.Configuration;

public class RetryOptions
{
    public const string SectionName = "RetryOptions";
    
    public int MaxRetryAttempts { get; set; } = 3;
    public int BaseDelayMilliseconds { get; set; } = 1000;
    public int MaxDelayMilliseconds { get; set; } = 10000;
    public double BackoffMultiplier { get; set; } = 2.0;
    public int JitterMilliseconds { get; set; } = 100;
    public int CircuitBreakerFailureThreshold { get; set; } = 5;
    public int CircuitBreakerDurationSeconds { get; set; } = 30;
    public int TimeoutSeconds { get; set; } = 30;
}
