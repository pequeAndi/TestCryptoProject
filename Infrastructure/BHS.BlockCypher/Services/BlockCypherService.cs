using BHS.Application.DTOs.BlockCypher;
using BHS.Application.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace BHS.BlockCypher.Services;

public class BlockCypherService : IBlockCypherService
{
    private readonly IHttpClientService _httpClientService;
    private readonly IBlockCypherUrlBuilder _urlBuilder;
    private readonly ILogger<BlockCypherService> _logger;

    public BlockCypherService(
        IHttpClientService httpClientService,
        IBlockCypherUrlBuilder urlBuilder,
        ILogger<BlockCypherService> logger)
    {
        _httpClientService = httpClientService;
        _urlBuilder = urlBuilder;
        _logger = logger;
    }

    public async Task<BlockCypherAddressDto?> GetAddressInfoAsync(string address, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting address info for {Address}", address);
        
        var endpoint = _urlBuilder.BuildAddressUrl(address);
        var result = await _httpClientService.GetAsync<BlockCypherAddressDto>(endpoint, cancellationToken);
        
        if (result != null)
        {
            _logger.LogInformation("Successfully retrieved address info for {Address}", address);
        }
        else
        {
            _logger.LogWarning("Failed to retrieve address info for {Address}", address);
        }
        
        return result;
    }

    public async Task<BlockCypherBlockDto?> GetBlockInfoAsync(int blockHeight, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting block info for height {BlockHeight}", blockHeight);
        
        var endpoint = _urlBuilder.BuildBlockByHeightUrl(blockHeight);
        var result = await _httpClientService.GetAsync<BlockCypherBlockDto>(endpoint, cancellationToken);
        
        if (result != null)
        {
            _logger.LogInformation("Successfully retrieved block info for height {BlockHeight}", blockHeight);
        }
        else
        {
            _logger.LogWarning("Failed to retrieve block info for height {BlockHeight}", blockHeight);
        }
        
        return result;
    }

    public async Task<BlockCypherBlockDto?> GetBlockInfoAsync(string blockHash, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting block info for hash {BlockHash}", blockHash);
        
        var endpoint = _urlBuilder.BuildBlockByHashUrl(blockHash);
        var result = await _httpClientService.GetAsync<BlockCypherBlockDto>(endpoint, cancellationToken);
        
        if (result != null)
        {
            _logger.LogInformation("Successfully retrieved block info for hash {BlockHash}", blockHash);
        }
        else
        {
            _logger.LogWarning("Failed to retrieve block info for hash {BlockHash}", blockHash);
        }
        
        return result;
    }

    public async Task<List<BlockCypherTransactionDto>> GetAddressTransactionsAsync(string address, int limit = 50, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting transactions for address {Address} with limit {Limit}", address, limit);
        
        var endpoint = _urlBuilder.BuildAddressTransactionsUrl(address, limit);
        var result = await _httpClientService.GetListAsync<BlockCypherTransactionDto>(endpoint, cancellationToken);
        
        _logger.LogInformation("Successfully retrieved {Count} transactions for address {Address}", 
            result.Count, address);
        
        return result;
    }
}