using BHS.Application.Interfaces.Services;
using BHS.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;

namespace BHS.Application.BlockCypher.Commands;

public record FetchHistoricalBlocksCommand(
    BlockchainType BlockchainType,
    int FromHeight,
    int ToHeight,
    bool IncludeTransactions = true
) : IRequest<FetchHistoricalBlocksResult>;

public record FetchHistoricalBlocksResult
{
    public bool Success { get; set; }
    public int BlocksProcessed { get; set; }
    public int TransactionsProcessed { get; set; }
    public int Errors { get; set; }
    public TimeSpan Duration { get; set; }
    public List<string> ErrorMessages { get; set; } = new();
}

public class FetchHistoricalBlocksCommandHandler : IRequestHandler<FetchHistoricalBlocksCommand, FetchHistoricalBlocksResult>
{
    private readonly IBlockchainSyncService _syncService;
    private readonly ILogger<FetchHistoricalBlocksCommandHandler> _logger;

    public FetchHistoricalBlocksCommandHandler(
        IBlockchainSyncService syncService,
        ILogger<FetchHistoricalBlocksCommandHandler> logger)
    {
        _syncService = syncService;
        _logger = logger;
    }

    public async Task<FetchHistoricalBlocksResult> Handle(FetchHistoricalBlocksCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Starting historical block fetch for {BlockchainType} from height {FromHeight} to {ToHeight}", 
            request.BlockchainType, request.FromHeight, request.ToHeight);

        try
        {
            var syncResult = await _syncService.SyncHistoricalBlocksAsync(
                request.BlockchainType, 
                request.FromHeight, 
                request.ToHeight, 
                cancellationToken);

            var result = new FetchHistoricalBlocksResult
            {
                Success = syncResult.Success,
                BlocksProcessed = syncResult.BlocksAdded,
                TransactionsProcessed = syncResult.TransactionsAdded,
                Errors = syncResult.Errors.Count,
                ErrorMessages = syncResult.Errors,
                Duration = syncResult.Duration
            };

            _logger.LogInformation("Historical block fetch completed for {BlockchainType}. " +
                "Blocks: {BlocksProcessed}, Transactions: {TransactionsProcessed}, Errors: {Errors}, Duration: {Duration}",
                request.BlockchainType, result.BlocksProcessed, result.TransactionsProcessed, result.Errors, result.Duration);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Critical error during historical block fetch for {BlockchainType}", 
                request.BlockchainType);
            
            return new FetchHistoricalBlocksResult
            {
                Success = false,
                BlocksProcessed = 0,
                TransactionsProcessed = 0,
                Errors = 1,
                ErrorMessages = new List<string> { $"Critical error: {ex.Message}" },
                Duration = TimeSpan.Zero
            };
        }
    }
}
