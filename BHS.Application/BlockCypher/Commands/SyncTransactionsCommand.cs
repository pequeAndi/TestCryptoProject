using BHS.Application.Interfaces.Services;
using BHS.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;

namespace BHS.Application.BlockCypher.Commands;

public record SyncTransactionsCommand(BlockchainType BlockchainType) : IRequest<SyncTransactionsResult>;

public record SyncTransactionsResult
{
    public bool Success { get; set; }
    public int TransactionsAdded { get; set; }
    public int BlocksProcessed { get; set; }
    public TimeSpan Duration { get; set; }
    public List<string> Errors { get; set; } = new();
}

public class SyncTransactionsCommandHandler : IRequestHandler<SyncTransactionsCommand, SyncTransactionsResult>
{
    private readonly IBlockchainSyncService _syncService;
    private readonly ILogger<SyncTransactionsCommandHandler> _logger;

    public SyncTransactionsCommandHandler(
        IBlockchainSyncService syncService,
        ILogger<SyncTransactionsCommandHandler> logger)
    {
        _syncService = syncService;
        _logger = logger;
    }

    public async Task<SyncTransactionsResult> Handle(SyncTransactionsCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Starting transaction sync for {BlockchainType}", request.BlockchainType);

        try
        {
            var syncResult = await _syncService.SyncTransactionsForExistingBlocksAsync(request.BlockchainType, cancellationToken);

            var result = new SyncTransactionsResult
            {
                Success = syncResult.Success,
                TransactionsAdded = syncResult.TransactionsAdded,
                BlocksProcessed = 0,
                Duration = syncResult.Duration,
                Errors = syncResult.Errors
            };

            _logger.LogInformation("Transaction sync completed for {BlockchainType}. " +
                "Transactions: {TransactionsAdded}, Duration: {Duration}",
                request.BlockchainType, result.TransactionsAdded, result.Duration);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Critical error during transaction sync for {BlockchainType}", 
                request.BlockchainType);
            
            return new SyncTransactionsResult
            {
                Success = false,
                TransactionsAdded = 0,
                BlocksProcessed = 0,
                Duration = TimeSpan.Zero,
                Errors = new List<string> { $"Critical error: {ex.Message}" }
            };
        }
    }
}
