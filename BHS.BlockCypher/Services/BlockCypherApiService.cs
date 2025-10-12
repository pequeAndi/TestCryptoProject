using System.Text.Json;
using AutoMapper;
using BHS.Application.Blockchain.Models;
using BHS.Application.BlockCypher.Models;
using BHS.Application.Interfaces.Services;
using BHS.BlockCypher.Configuration;
using BHS.BlockCypher.Responses;
using BHS.Domain.Enums;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;

namespace BHS.BlockCypher.Services;

public sealed class BlockCypherApiService : IBlockCypherApiService 
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<BlockCypherApiService> _logger;
    private readonly IMapper _mapper;
    private readonly BlockCypherOptions _options;
    private readonly IRetryService _retryService;
    private readonly IPollingService _pollingService;

    public BlockCypherApiService(
        HttpClient httpClient, 
        ILogger<BlockCypherApiService> logger, 
        IOptions<BlockCypherOptions> options, 
        IMapper mapper,
        IRetryService retryService,
        IPollingService pollingService)
    {
        _httpClient = httpClient;
        _logger = logger;
        _mapper = mapper;
        _options = options.Value;
        _retryService = retryService;
        _pollingService = pollingService;
    }

    public async Task<BlockchainModel?> GetLatestBlockchainInfoAsync(BlockchainType blockchainType)
    {
        var operationName = $"GetLatestBlockchainInfo_{blockchainType}";
        
        return await _retryService.ExecuteWithRetryAsync(async () =>
        {
            var baseUrl = GetBaseUrl(blockchainType);
            var endpoint = $"{baseUrl}?token={_options.Token}";
            
            _logger.LogInformation("Fetching latest blockchain info for {BlockchainType} from {Endpoint}", blockchainType, endpoint);

            var response = await _httpClient.GetAsync(endpoint);
            response.EnsureSuccessStatusCode();

            var jsonContent = await response.Content.ReadAsStringAsync();
            var blockchainData = JsonSerializer.Deserialize<BlockchainResponse>(jsonContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (blockchainData == null)
            {
                _logger.LogWarning("No blockchain data found for {BlockchainType}", blockchainType);
                return null;
            }

            _logger.LogInformation("Successfully fetched blockchain info for {BlockchainType} at height {Height}", 
                blockchainType, blockchainData.Height);
            return _mapper.Map<BlockchainModel>(blockchainData);
        }, operationName);
    }

    public async Task<BlockModel?> GetBlockByHeightAsync(BlockchainType blockchainType, int height)
    {
        var operationName = $"GetBlockByHeight_{blockchainType}_{height}";
        
        return await _retryService.ExecuteWithRetryAsync(async () =>
        {
            var baseUrl = GetBaseUrl(blockchainType);
            var endpoint = $"{baseUrl}/blocks/{height}?token={_options.Token}";
            
            _logger.LogInformation("Fetching block {Height} for {BlockchainType} from {Endpoint}", height, blockchainType, endpoint);

            var response = await _httpClient.GetAsync(endpoint);
            response.EnsureSuccessStatusCode();

            var jsonContent = await response.Content.ReadAsStringAsync();
            var blockData = JsonSerializer.Deserialize<BlockResponse>(jsonContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            _logger.LogInformation("Successfully fetched block {Height} for {BlockchainType}", height, blockchainType);
            return _mapper.Map<BlockModel>(blockData);
        }, operationName);
    }

    public async Task<BlockModel?> GetBlockByHashAsync(BlockchainType blockchainType, string hash)
    {
        try
        {
            var baseUrl = GetBaseUrl(blockchainType);
            var endpoint = $"{baseUrl}/blocks/{hash}?token={_options.Token}";
            
            _logger.LogInformation("Fetching block {Hash} for {BlockchainType} from {Endpoint}", hash, blockchainType, endpoint);

            var response = await _httpClient.GetAsync(endpoint);
            response.EnsureSuccessStatusCode();

            var jsonContent = await response.Content.ReadAsStringAsync();
            var blockData = JsonSerializer.Deserialize<BlockResponse>(jsonContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            _logger.LogInformation("Successfully fetched block {Hash} for {BlockchainType}", hash, blockchainType);
            return _mapper.Map<BlockModel>(blockData);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching block {Hash} for {BlockchainType}", hash, blockchainType);
            throw new Exception($"Failed to fetch block {hash} for {blockchainType}: {ex.Message}", ex);
        }
    }

    public async Task<TransactionModel?> GetTransactionAsync(BlockchainType blockchainType, string transactionHash)
    {
        try
        {
            var baseUrl = GetBaseUrl(blockchainType);
            var endpoint = $"{baseUrl}/txs/{transactionHash}?token={_options.Token}";
            
            _logger.LogInformation("Fetching transaction {Hash} for {BlockchainType} from {Endpoint}", transactionHash, blockchainType, endpoint);

            var response = await _httpClient.GetAsync(endpoint);
            response.EnsureSuccessStatusCode();

            var jsonContent = await response.Content.ReadAsStringAsync();
            var transactionData = JsonSerializer.Deserialize<TransactionResponse>(jsonContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            _logger.LogInformation("Successfully fetched transaction {Hash} for {BlockchainType}", transactionHash, blockchainType);
            return _mapper.Map<TransactionModel>(transactionData);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching transaction {Hash} for {BlockchainType}", transactionHash, blockchainType);
            throw new Exception($"Failed to fetch transaction {transactionHash} for {blockchainType}: {ex.Message}", ex);
        }
    }

    public async Task<TransactionModel[]> GetBlockTransactionsAsync(BlockchainType blockchainType, string blockHash)
    {
        try
        {
            var allTransactions = new List<TransactionModel>();
            var baseUrl = GetBaseUrl(blockchainType);
            
            _logger.LogInformation("Fetching all transactions for block {Hash} for {BlockchainType}", blockHash, blockchainType);

            var block = await GetBlockByHashAsync(blockchainType, blockHash);
            if (block == null)
            {
                _logger.LogWarning("Block {Hash} not found for {BlockchainType}", blockHash, blockchainType);
                return [];
            }

            _logger.LogInformation("Block {Hash} has {TransactionCount} transactions", blockHash, block.TransactionCount);

            await FetchAllTransactionsFromBlockAsync(blockchainType, blockHash, allTransactions);

            _logger.LogInformation("Successfully fetched {Count} transactions for block {Hash} for {BlockchainType}", 
                allTransactions.Count, blockHash, blockchainType);
            return allTransactions.ToArray();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching transactions for block {Hash} for {BlockchainType}", blockHash, blockchainType);
            throw new Exception($"Failed to fetch transactions for block {blockHash} for {blockchainType}: {ex.Message}", ex);
        }
    }

    private async Task FetchAllTransactionsFromBlockAsync(BlockchainType blockchainType, string blockHash, List<TransactionModel> allTransactions)
    {
        try
        {
            var block = await GetBlockByHashAsync(blockchainType, blockHash);
            if (block?.TransactionIds == null || block.TransactionIds.Length == 0)
            {
                _logger.LogWarning("No transaction IDs found for block {Hash}", blockHash);
                return;
            }

            _logger.LogInformation("Block {Hash} has {Count} transaction IDs to fetch", blockHash, block.TransactionIds.Length);

            var transactionDetails = await FetchTransactionDetailsAsync(block.TransactionIds, blockchainType);
            allTransactions.AddRange(transactionDetails);

            _logger.LogInformation("Successfully fetched {Count} transaction details for block {Hash}", 
                transactionDetails.Length, blockHash);

            if (!string.IsNullOrEmpty(block.NextTransactionIds))
            {
                await FetchNextTransactionsAsync(block.NextTransactionIds, blockchainType, allTransactions);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching transactions from block {Hash}", blockHash);
            throw;
        }
    }

    private async Task FetchNextTransactionsAsync(string nextTxidsUrl, BlockchainType blockchainType, List<TransactionModel> allTransactions)
    {
        try
        {
            _logger.LogDebug("Fetching next transactions from {NextTxidsUrl}", nextTxidsUrl);

            var response = await _httpClient.GetAsync(nextTxidsUrl);
            response.EnsureSuccessStatusCode();

            var jsonContent = await response.Content.ReadAsStringAsync();
            var nextBlockData = JsonSerializer.Deserialize<BlockResponse>(jsonContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (nextBlockData?.TransactionIds?.Length > 0)
            {
                var nextTransactionDetails = await FetchTransactionDetailsAsync(nextBlockData.TransactionIds, blockchainType);
                allTransactions.AddRange(nextTransactionDetails);
                _logger.LogDebug("Added {Count} transactions from next_txids", nextTransactionDetails.Length);

                if (!string.IsNullOrEmpty(nextBlockData.NextTransactionIds))
                {
                    await FetchNextTransactionsAsync(nextBlockData.NextTransactionIds, blockchainType, allTransactions);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching next transactions from {NextTxidsUrl}", nextTxidsUrl);
        }
    }


    private async Task<TransactionModel[]> FetchTransactionDetailsAsync(string[] transactionHashes, BlockchainType blockchainType)
    {
        var transactions = new List<TransactionModel>();
        
        const int batchSize = 10;
        for (int i = 0; i < transactionHashes.Length; i += batchSize)
        {
            var batch = transactionHashes.Skip(i).Take(batchSize).ToArray();
            var batchTasks = batch.Select(async hash =>
            {
                try
                {
                    return await GetTransactionAsync(blockchainType, hash);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to fetch transaction details for hash {Hash}", hash);
                    return null;
                }
            });

            var batchResults = await Task.WhenAll(batchTasks);
            var validTransactions = batchResults.Where(t => t != null).Cast<TransactionModel>().ToArray();
            transactions.AddRange(validTransactions);
            
            if (i + batchSize < transactionHashes.Length)
            {
                await Task.Delay(200);
            }
        }

        return transactions.ToArray();
    }

    private string GetBaseUrl(BlockchainType blockchainType)
    {
        var networkPath = blockchainType switch
        {
            BlockchainType.Bitcoin => _options.NetworkUrls["Bitcoin"],
            BlockchainType.Ethereum => _options.NetworkUrls["Ethereum"],
            BlockchainType.Litecoin => _options.NetworkUrls["Litecoin"],
            BlockchainType.Dash => _options.NetworkUrls["Dash"],
            _ => throw new ArgumentException($"Unsupported blockchain type: {blockchainType}")
        };
        
        return $"{_options.BaseUrl}/{networkPath}";
    }

    public async Task<BlockModel> PollForBlockByHeightAsync(BlockchainType blockchainType, int height, int maxAttempts = 10, int delayMilliseconds = 2000)
    {
        var operationName = $"PollForBlockByHeight_{blockchainType}_{height}";
        
        return await _pollingService.PollUntilNotNullAsync(
            async () => await GetBlockByHeightAsync(blockchainType, height),
            operationName,
            maxAttempts,
            delayMilliseconds);
    }

    public async Task<BlockModel> PollForLatestBlockAsync(BlockchainType blockchainType, int minHeight, int maxAttempts = 10, int delayMilliseconds = 2000)
    {
        var operationName = $"PollForLatestBlock_{blockchainType}_minHeight_{minHeight}";
        
        var blockchainInfo = await _pollingService.PollUntilConditionAsync(
            async () => await GetLatestBlockchainInfoAsync(blockchainType),
            blockchain => blockchain != null && blockchain.Height >= minHeight,
            operationName,
            maxAttempts,
            delayMilliseconds);

        // Get the actual block by height
        var block = await GetBlockByHeightAsync(blockchainType, blockchainInfo!.Height);
        if (block == null)
        {
            throw new InvalidOperationException($"Block with height {blockchainInfo.Height} not found");
        }
        
        return block;
    }
}
