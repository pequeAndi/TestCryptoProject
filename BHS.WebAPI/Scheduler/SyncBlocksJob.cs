using BHS.Application.BlockCypher.Commands;
using MediatR;

namespace BHS.WebAPI.Scheduler;

public class SyncBlocksJob : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<SyncBlocksJob> _logger;
    private readonly IConfiguration _configuration;
    private readonly TimeSpan _syncInterval;

    public SyncBlocksJob(
        IServiceProvider serviceProvider,
        ILogger<SyncBlocksJob> logger,
        IConfiguration configuration)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _configuration = configuration;
        
        var intervalSeconds = _configuration.GetValue("BlockchainSync:IntervalSeconds", 300);
        _syncInterval = TimeSpan.FromSeconds(intervalSeconds);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var isActive = _configuration.GetValue<bool>("BlockchainSync:IsActive", true);
        
        if (!isActive)
        {
            _logger.LogInformation("Blockchain Sync Background Service is disabled in configuration");
            return;
        }

        _logger.LogInformation("Blockchain Sync Background Service started. Sync interval: {Interval}", _syncInterval);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await SyncBlockchainsAsync(stoppingToken);
                await Task.Delay(_syncInterval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Blockchain Sync Background Service is stopping...");
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during blockchain synchronization");
                
                var retryDelayMs = _configuration.GetValue<int>("BlockchainSync:RetryDelayMs", 1000);
                await Task.Delay(TimeSpan.FromMilliseconds(retryDelayMs), stoppingToken);
            }
        }
    }

    private async Task SyncBlockchainsAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        var command = new SyncAllBlockchainsCommand();
        var result = await mediator.Send(command, cancellationToken);

        if (result.Success)
        {
            _logger.LogInformation("Sync completed successfully. Added {TotalBlocks} blocks, {TotalTransactions} transactions in {Duration}",
                result.BlocksAdded, result.TransactionsAdded, result.Duration);
        }
        else
        {
            _logger.LogWarning("Sync completed with errors. Added {TotalBlocks} blocks, {TotalTransactions} transactions in {Duration}. Errors: {Errors}",
                result.BlocksAdded, result.TransactionsAdded, result.Duration, string.Join("; ", result.Errors));
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Blockchain Sync Background Service is stopping...");
        await base.StopAsync(cancellationToken);
    }
}