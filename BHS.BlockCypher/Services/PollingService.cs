using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using BHS.BlockCypher.Configuration;

namespace BHS.BlockCypher.Services;

public interface IPollingService
{
    Task<T> PollUntilConditionAsync<T>(
        Func<Task<T>> operation,
        Func<T, bool> condition,
        string operationName,
        int maxAttempts = 10,
        int delayMilliseconds = 2000,
        CancellationToken cancellationToken = default);
    
    Task<T> PollUntilNotNullAsync<T>(
        Func<Task<T?>> operation,
        string operationName,
        int maxAttempts = 10,
        int delayMilliseconds = 2000,
        CancellationToken cancellationToken = default) where T : class;
}

public class PollingService : IPollingService
{
    private readonly ILogger<PollingService> _logger;
    private readonly IRetryService _retryService;
    private readonly RetryOptions _options;

    public PollingService(ILogger<PollingService> logger, IRetryService retryService, IOptions<RetryOptions> options)
    {
        _logger = logger;
        _retryService = retryService;
        _options = options.Value;
    }

    public async Task<T> PollUntilConditionAsync<T>(
        Func<Task<T>> operation,
        Func<T, bool> condition,
        string operationName,
        int maxAttempts = 10,
        int delayMilliseconds = 2000,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting polling for {OperationName} with max {MaxAttempts} attempts", 
            operationName, maxAttempts);

        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                _logger.LogDebug("Polling attempt {Attempt}/{MaxAttempts} for {OperationName}", 
                    attempt, maxAttempts, operationName);

                var result = await _retryService.ExecuteWithRetryAsync(operation, $"{operationName}_attempt_{attempt}", cancellationToken);

                if (condition(result))
                {
                    _logger.LogInformation("Polling condition met for {OperationName} on attempt {Attempt}", 
                        operationName, attempt);
                    return result;
                }

                _logger.LogDebug("Condition not met for {OperationName} on attempt {Attempt}, continuing polling", 
                    operationName, attempt);

                if (attempt < maxAttempts)
                {
                    await Task.Delay(delayMilliseconds, cancellationToken);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Polling attempt {Attempt} failed for {OperationName}", 
                    attempt, operationName);

                if (attempt == maxAttempts)
                {
                    _logger.LogError(ex, "All polling attempts failed for {OperationName}", operationName);
                    throw;
                }

                await Task.Delay(delayMilliseconds, cancellationToken);
            }
        }

        throw new InvalidOperationException($"Polling failed for {operationName} after {maxAttempts} attempts");
    }

    public async Task<T> PollUntilNotNullAsync<T>(
        Func<Task<T?>> operation,
        string operationName,
        int maxAttempts = 10,
        int delayMilliseconds = 2000,
        CancellationToken cancellationToken = default) where T : class
    {
        return await PollUntilConditionAsync(
            async () => await operation() ?? throw new InvalidOperationException("Result is null"),
            result => result != null,
            operationName,
            maxAttempts,
            delayMilliseconds,
            cancellationToken);
    }
}
