using AutoMapper;
using BHS.Application.BlockCypher.Models;
using BHS.Application.Interfaces.Repositories;
using BHS.Application.Interfaces.Services;
using BHS.Domain.Entities.V2;
using BHS.Domain.Enums;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace BHS.Application.BlockCypher.Services;

public class BlockchainSyncService : IBlockchainSyncService
{
    private readonly IBlockCypherApiService _apiService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<BlockchainSyncService> _logger;
    private readonly IConfiguration _configuration;

    public BlockchainSyncService(
        IBlockCypherApiService apiService,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<BlockchainSyncService> logger,
        IConfiguration configuration)
    {
        _apiService = apiService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task<SyncResult> SyncBlockchainAsync(BlockchainType blockchainType, CancellationToken cancellationToken = default)
    {
        var startTime = DateTime.UtcNow;
        var result = new SyncResult
        {
            BlockchainType = blockchainType,
            StartTime = startTime
        };

        try
        {
            _logger.LogInformation("Starting blockchain sync for {BlockchainType}", blockchainType);

            var latestBlockFromApi = await GetLatestBlockFromApiAsync(blockchainType);
            if (latestBlockFromApi == null)
            {
                result.Success = false;
                result.Errors.Add("Could not get latest block from API");
                return result;
            }

            var latestBlockFromDb = await GetLatestBlockFromDatabaseAsync(blockchainType);

            if (latestBlockFromDb == null)
            {
                _logger.LogInformation("Database is empty for {BlockchainType}, starting from latest block {Height}", 
                    blockchainType, latestBlockFromApi.Height);
                
                await SyncBlockWithTransactionsAsync(latestBlockFromApi, blockchainType, cancellationToken);
                result.BlocksAdded = 1;
            }
            else if (latestBlockFromApi.Height > latestBlockFromDb.Height)
            {
                var fromHeight = latestBlockFromDb.Height + 1;
                var toHeight = latestBlockFromApi.Height;
                
                _logger.LogInformation("Found {Count} new blocks for {BlockchainType} (from {FromHeight} to {ToHeight})", 
                    toHeight - fromHeight + 1, blockchainType, fromHeight, toHeight);
                
                var blocksAdded = await SyncBlocksRangeAsync(blockchainType, fromHeight, toHeight, cancellationToken);
                result.BlocksAdded = blocksAdded;
            }
            else
            {
                _logger.LogInformation("No new blocks found for {BlockchainType}. Latest: API={ApiHeight}, DB={DbHeight}", 
                    blockchainType, latestBlockFromApi.Height, latestBlockFromDb.Height);
            }

            var transactionsSyncResult = await SyncTransactionsForExistingBlocksAsync(blockchainType, cancellationToken);
            result.TransactionsAdded = transactionsSyncResult.TransactionsAdded;

            result.Success = true;
            result.Duration = DateTime.UtcNow - startTime;

            _logger.LogInformation("Blockchain sync completed for {BlockchainType}. Blocks: {BlocksAdded}, Transactions: {TransactionsAdded}, Duration: {Duration}",
                blockchainType, result.BlocksAdded, result.TransactionsAdded, result.Duration);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during blockchain sync for {BlockchainType}", blockchainType);
            result.Success = false;
            result.Errors.Add($"Sync error: {ex.Message}");
            result.Duration = DateTime.UtcNow - startTime;
            return result;
        }
    }

    public async Task<SyncResult> SyncHistoricalBlocksAsync(BlockchainType blockchainType, int fromHeight, int toHeight, CancellationToken cancellationToken = default)
    {
        var startTime = DateTime.UtcNow;
        var result = new SyncResult
        {
            BlockchainType = blockchainType,
            StartTime = startTime
        };

        try
        {
            _logger.LogInformation("Starting historical sync for {BlockchainType} from {FromHeight} to {ToHeight}", 
                blockchainType, fromHeight, toHeight);

            var blocksAdded = await SyncBlocksRangeAsync(blockchainType, fromHeight, toHeight, cancellationToken);
            result.BlocksAdded = blocksAdded;
            result.Success = true;
            result.Duration = DateTime.UtcNow - startTime;

            _logger.LogInformation("Historical sync completed for {BlockchainType}. Blocks: {BlocksAdded}, Duration: {Duration}",
                blockchainType, result.BlocksAdded, result.Duration);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during historical sync for {BlockchainType}", blockchainType);
            result.Success = false;
            result.Errors.Add($"Historical sync error: {ex.Message}");
            result.Duration = DateTime.UtcNow - startTime;
            return result;
        }
    }

    public async Task<SyncResult> SyncTransactionsForExistingBlocksAsync(BlockchainType blockchainType, CancellationToken cancellationToken = default)
    {
        var startTime = DateTime.UtcNow;
        var result = new SyncResult
        {
            BlockchainType = blockchainType,
            StartTime = startTime
        };

        try
        {
            _logger.LogInformation("Starting transaction sync for existing blocks in {BlockchainType}", blockchainType);

            var blocksWithoutTransactions = await GetBlocksWithoutTransactionsAsync(blockchainType);
            
            if (!blocksWithoutTransactions.Any())
            {
                _logger.LogInformation("No blocks without transactions found for {BlockchainType}", blockchainType);
                result.Success = true;
                result.Duration = DateTime.UtcNow - startTime;
                return result;
            }

            _logger.LogInformation("Found {Count} blocks without transactions for {BlockchainType}", 
                blocksWithoutTransactions.Count(), blockchainType);

            var transactionsAdded = 0;
            var maxBlocksPerSync = _configuration.GetValue<int>("BlockchainSync:MaxBlocksPerSync", 10);
            var delayBetweenRequestsMs = _configuration.GetValue<int>("BlockchainSync:DelayBetweenRequestsMs", 100);

            foreach (var block in blocksWithoutTransactions.Take(maxBlocksPerSync))
            {
                try
                {
                    var blockTransactions = await _apiService.GetBlockTransactionsAsync(blockchainType, block.Hash);
                    if (blockTransactions.Length > 0)
                    {
                        await SaveTransactionsForBlockAsync(block, blockTransactions, blockchainType, cancellationToken);
                        transactionsAdded += blockTransactions.Length;
                        _logger.LogDebug("Added {Count} transactions for block {Hash}", blockTransactions.Length, block.Hash);
                    }

                    await Task.Delay(delayBetweenRequestsMs, cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error syncing transactions for block {Hash}", block.Hash);
                    result.Errors.Add($"Error syncing transactions for block {block.Hash}: {ex.Message}");
                }
            }

            result.TransactionsAdded = transactionsAdded;
            result.Success = true;
            result.Duration = DateTime.UtcNow - startTime;

            _logger.LogInformation("Transaction sync completed for {BlockchainType}. Transactions: {TransactionsAdded}, Duration: {Duration}",
                blockchainType, result.TransactionsAdded, result.Duration);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during transaction sync for {BlockchainType}", blockchainType);
            result.Success = false;
            result.Errors.Add($"Transaction sync error: {ex.Message}");
            result.Duration = DateTime.UtcNow - startTime;
            return result;
        }
    }

    private async Task<BlockModel?> GetLatestBlockFromApiAsync(BlockchainType blockchainType)
    {
        try
        {
            var blockchainInfo = await _apiService.GetLatestBlockchainInfoAsync(blockchainType);
            if (blockchainInfo?.LatestBlock != null)
            {
                return blockchainInfo.LatestBlock;
            }

            var currentHeight = blockchainInfo?.Height ?? 0;
            for (int height = currentHeight; height > Math.Max(0, currentHeight - 10); height--)
            {
                var block = await _apiService.GetBlockByHeightAsync(blockchainType, height);
                if (block != null)
                {
                    return block;
                }
            }

            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting latest block from API for {BlockchainType}", blockchainType);
            return null;
        }
    }

    private async Task<BlockEntity?> GetLatestBlockFromDatabaseAsync(BlockchainType blockchainType)
    {
        try
        {
            return await _unitOfWork.Blocks.GetLatestByBlockchainTypeAsync(blockchainType);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting latest block from database for {BlockchainType}", blockchainType);
            return null;
        }
    }

    private async Task<int> SyncBlocksRangeAsync(BlockchainType blockchainType, int fromHeight, int toHeight, CancellationToken cancellationToken)
    {
        var addedBlocks = 0;
        var maxBlocksPerSync = _configuration.GetValue<int>("BlockchainSync:MaxBlocksPerSync", 10);
        var delayBetweenRequestsMs = _configuration.GetValue<int>("BlockchainSync:DelayBetweenRequestsMs", 100);
        var retryAttempts = _configuration.GetValue<int>("BlockchainSync:RetryAttempts", 3);

        var endHeight = Math.Min(toHeight, fromHeight + maxBlocksPerSync - 1);

        for (int height = fromHeight; height <= endHeight; height++)
        {
            var success = await SyncBlockWithRetryAsync(blockchainType, height, retryAttempts, cancellationToken);
            if (success)
            {
                addedBlocks++;
            }

            if (height < endHeight)
            {
                await Task.Delay(delayBetweenRequestsMs, cancellationToken);
            }
        }

        return addedBlocks;
    }

    private async Task<bool> SyncBlockWithRetryAsync(BlockchainType blockchainType, int height, int retryAttempts, CancellationToken cancellationToken)
    {
        for (int attempt = 1; attempt <= retryAttempts; attempt++)
        {
            try
            {
                var blockDto = await _apiService.GetBlockByHeightAsync(blockchainType, height);
                if (blockDto != null)
                {
                    await SyncBlockWithTransactionsAsync(blockDto, blockchainType, cancellationToken);
                    return true;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error syncing block {Height} for {BlockchainType} (attempt {Attempt}/{RetryAttempts})", 
                    height, blockchainType, attempt, retryAttempts);
                
                if (attempt < retryAttempts)
                {
                    var retryDelayMs = _configuration.GetValue<int>("BlockchainSync:RetryDelayMs", 1000);
                    await Task.Delay(retryDelayMs, cancellationToken);
                }
            }
        }

        _logger.LogError("Failed to sync block {Height} for {BlockchainType} after {RetryAttempts} attempts", 
            height, blockchainType, retryAttempts);
        return false;
    }

    private async Task SyncBlockWithTransactionsAsync(BlockModel blockDto, BlockchainType blockchainType, CancellationToken cancellationToken)
    {
        var existingBlock = await _unitOfWork.Blocks.GetByHashAsync(blockDto.Hash);
        if (existingBlock != null)
        {
            _logger.LogDebug("Block {Hash} already exists in database", blockDto.Hash);
            return;
        }

        var block = _mapper.Map<BlockEntity>(blockDto);
        block.BlockchainType = blockchainType;

        await _unitOfWork.Blocks.AddAsync(block, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogDebug("Block {Hash} saved with ID: {BlockId}", block.Hash, block.Id);

        var transactions = await _apiService.GetBlockTransactionsAsync(blockchainType, block.Hash);
        if (transactions.Length > 0)
        {
            await SaveTransactionsForBlockAsync(block, transactions, blockchainType, cancellationToken);
            _logger.LogDebug("Added {Count} transactions for block {Hash}", transactions.Length, block.Hash);
        }
    }

    private async Task SaveTransactionsForBlockAsync(BlockEntity block, TransactionModel[] transactions, BlockchainType blockchainType, CancellationToken cancellationToken)
    {
        foreach (var transactionDto in transactions)
        {
            try
            {
                var existingTransaction = await _unitOfWork.Transactions.GetByHashAsync(transactionDto.Hash);
                if (existingTransaction != null)
                {
                    continue;
                }

                var transaction = _mapper.Map<TransactionEntity>(transactionDto);
                transaction.BlockchainType = blockchainType;
                transaction.BlockId = block.Id;

                await _unitOfWork.Transactions.AddAsync(transaction, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                if (transactionDto.Inputs?.Count > 0)
                {
                    foreach (var inputDto in transactionDto.Inputs)
                    {
                        var input = _mapper.Map<TransactionInputEntity>(inputDto);
                        input.TransactionId = transaction.Id;
                        await _unitOfWork.TransactionInputs.AddAsync(input, cancellationToken);
                    }
                }

                if (transactionDto.Outputs?.Count > 0)
                {
                    foreach (var outputDto in transactionDto.Outputs)
                    {
                        var output = _mapper.Map<TransactionOutputEntity>(outputDto);
                        output.TransactionId = transaction.Id;
                        await _unitOfWork.TransactionOutputs.AddAsync(output, cancellationToken);
                    }
                }

                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving transaction {Hash} for block {BlockHash}", 
                    transactionDto.Hash, block.Hash);
            }
        }
    }

    private async Task<IEnumerable<BlockEntity>> GetBlocksWithoutTransactionsAsync(BlockchainType blockchainType)
    {
        var blocks = await _unitOfWork.Blocks.GetByBlockchainTypeAsync(blockchainType);
        var blocksWithoutTransactions = new List<BlockEntity>();

        foreach (var block in blocks)
        {
            var transactionCount = await _unitOfWork.Transactions.CountByBlockIdAsync(block.Id);
            if (transactionCount == 0)
            {
                blocksWithoutTransactions.Add(block);
            }
        }

        return blocksWithoutTransactions;
    }
}
