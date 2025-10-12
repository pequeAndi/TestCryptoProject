using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using BHS.BlockCypher.Configuration;

namespace BHS.BlockCypher.Services;

public interface IRetryService
{
    Task<T> ExecuteWithRetryAsync<T>(Func<Task<T>> operation, string operationName, CancellationToken cancellationToken = default);
    Task ExecuteWithRetryAsync(Func<Task> operation, string operationName, CancellationToken cancellationToken = default);
}

public class RetryService : IRetryService
{
    private readonly ILogger<RetryService> _logger;
    private readonly RetryOptions _options;

    public RetryService(ILogger<RetryService> logger, IOptions<RetryOptions> options)
    {
        _logger = logger;
        _options = options.Value;
    }

    public async Task<T> ExecuteWithRetryAsync<T>(Func<Task<T>> operation, string operationName, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Executing operation {OperationName} with retry policy", operationName);
        
        Exception? lastException = null;
        
        for (int attempt = 1; attempt <= _options.MaxRetryAttempts; attempt++)
        {
            try
            {
                _logger.LogDebug("Attempt {Attempt}/{MaxAttempts} for operation {OperationName}", 
                    attempt, _options.MaxRetryAttempts, operationName);
                
                var result = await operation();
                
                if (attempt > 1)
                {
                    _logger.LogInformation("Operation {OperationName} succeeded on attempt {Attempt}", 
                        operationName, attempt);
                }
                
                return result;
            }
            catch (Exception ex) when (ShouldRetry(ex, attempt))
            {
                lastException = ex;
                _logger.LogWarning(ex, "Attempt {Attempt} failed for operation {OperationName}. Retrying...", 
                    attempt, operationName);
                
                if (attempt < _options.MaxRetryAttempts)
                {
                    var delay = CalculateDelay(attempt);
                    await Task.Delay(delay, cancellationToken);
                }
            }
        }

        _logger.LogError(lastException, "Operation {OperationName} failed after {MaxAttempts} attempts", 
            operationName, _options.MaxRetryAttempts);
        throw lastException ?? new InvalidOperationException($"Operation {operationName} failed");
    }

    public async Task ExecuteWithRetryAsync(Func<Task> operation, string operationName, CancellationToken cancellationToken = default)
    {
        await ExecuteWithRetryAsync(async () =>
        {
            await operation();
            return true;
        }, operationName, cancellationToken);
    }

    private bool ShouldRetry(Exception exception, int attempt)
    {
        if (attempt >= _options.MaxRetryAttempts)
            return false;

        return exception switch
        {
            HttpRequestException => true,
            TaskCanceledException => true,
            TimeoutException => true,
            _ => false
        };
    }

    private TimeSpan CalculateDelay(int attempt)
    {
        var baseDelay = TimeSpan.FromMilliseconds(_options.BaseDelayMilliseconds);
        var exponentialDelay = TimeSpan.FromMilliseconds(
            baseDelay.TotalMilliseconds * Math.Pow(_options.BackoffMultiplier, attempt - 1));
        
        var maxDelay = TimeSpan.FromMilliseconds(_options.MaxDelayMilliseconds);
        var delay = exponentialDelay > maxDelay ? maxDelay : exponentialDelay;
        
        // Add jitter
        var jitter = Random.Shared.Next(0, _options.JitterMilliseconds);
        return delay.Add(TimeSpan.FromMilliseconds(jitter));
    }
}