using System.Net;
using System.Text;
using System.Text.Json;
using AutoMapper;
using BHS.Application.BlockCypher.WebHooks.Models;
using BHS.Application.Interfaces.Services;
using BHS.BlockCypher.Models;
using BHS.BlockCypher.Configuration;
using BHS.Domain.Enums;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;

namespace BHS.BlockCypher.Services;

public class WebHookService : IWebHookService
{
    private readonly HttpClient _httpClient;
    private readonly IMapper _mapper;
    private readonly ILogger<WebHookService> _logger;
    private readonly BlockCypherOptions _options;

    public WebHookService(HttpClient httpClient, IMapper mapper, ILogger<WebHookService> logger, IOptions<BlockCypherOptions> options)
    {
        _httpClient = httpClient;
        _mapper = mapper;
        _logger = logger;
        _options = options.Value;
        
        _logger.LogInformation("BlockCypherOptions loaded - Token: {Token}, BaseUrl: {BaseUrl}", 
            string.IsNullOrEmpty(_options.Token) ? "EMPTY" : _options.Token.Substring(0, Math.Min(8, _options.Token.Length)) + "...", _options.BaseUrl);
    }

    public async Task<WebHookEventModel?> CreateWebHookAsync(BlockchainType blockchainType, CreateWebHookModel request, CancellationToken ct = default)
    {
        try
        {
            var baseUrl = GetBaseUrl(blockchainType);
            var endpoint = $"{baseUrl}/hooks?token={_options.Token}";

            _logger.LogInformation("Creating WebHook for {BlockchainType} with event {Event} to {Url}", 
                blockchainType, request.Event, request.Url);

            var jsonContent = JsonSerializer.Serialize( _mapper.Map<CreateWebHookRequest>(request));
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(endpoint, content);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            var webHookEvent = JsonSerializer.Deserialize<WebHookEventResponse>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            _logger.LogInformation("WebHook created successfully with ID: {WebHookId}", webHookEvent?.Id);
            return _mapper.Map<WebHookEventModel>(webHookEvent);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating WebHook for {BlockchainType}", blockchainType);
            throw new Exception($"Failed to create WebHook for {blockchainType}: {ex.Message}", ex);
        }
    }

    public async Task<IEnumerable<WebHookEventModel>> GetWebHooksAsync(BlockchainType blockchainType, CancellationToken ct = default)
    {
        try
        {
            var baseUrl = GetBaseUrl(blockchainType);
            var endpoint = $"{baseUrl}/hooks?token={_options.Token}";

            _logger.LogInformation("Getting WebHooks for {BlockchainType}", blockchainType);

            var response = await _httpClient.GetAsync(endpoint);
            
            if (response.StatusCode == HttpStatusCode.TooManyRequests)
            {
                _logger.LogWarning("Rate limit exceeded for {BlockchainType}. Returning empty list.", blockchainType);
                return [];
            }
            
            response.EnsureSuccessStatusCode();

            var jsonContent = await response.Content.ReadAsStringAsync();
            var webHooks = JsonSerializer.Deserialize<WebHookEventResponse[]>(jsonContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            _logger.LogInformation("Retrieved {Count} WebHooks for {BlockchainType}", webHooks?.Length ?? 0, blockchainType);
            return _mapper.Map<WebHookEventModel[]>(webHooks) ?? [];
        }
        catch (HttpRequestException ex) when (ex.Message.Contains("429"))
        {
            _logger.LogWarning("Rate limit exceeded for {BlockchainType}. Returning empty list.", blockchainType);
            return [];
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting WebHooks for {BlockchainType}", blockchainType);
            throw new Exception($"Failed to get WebHooks for {blockchainType}: {ex.Message}", ex);
        }
    }

    public async Task<WebHookEventModel?> GetWebHookAsync(BlockchainType blockchainType, string webHookId, CancellationToken ct = default)
    {
        try
        {
            var baseUrl = GetBaseUrl(blockchainType);
            var endpoint = $"{baseUrl}/hooks/{webHookId}?token={_options.Token}";

            _logger.LogInformation("Getting WebHook {WebHookId} for {BlockchainType}", webHookId, blockchainType);

            var response = await _httpClient.GetAsync(endpoint);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                _logger.LogWarning("WebHook {WebHookId} not found for {BlockchainType}", webHookId, blockchainType);
                return null;
            }

            response.EnsureSuccessStatusCode();

            var jsonContent = await response.Content.ReadAsStringAsync();
            var webHookEvent = JsonSerializer.Deserialize<WebHookEventResponse>(jsonContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            _logger.LogInformation("Retrieved WebHook {WebHookId} for {BlockchainType}", webHookId, blockchainType);
            return _mapper.Map<WebHookEventModel>(webHookEvent) ;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting WebHook {WebHookId} for {BlockchainType}", webHookId, blockchainType);
            throw new Exception($"Failed to get WebHook {webHookId} for {blockchainType}: {ex.Message}", ex);
        }
    }

    public async Task<bool> DeleteWebHookAsync(BlockchainType blockchainType, string webHookId, CancellationToken ct = default)
    {
        try
        {
            var baseUrl = GetBaseUrl(blockchainType);
            var endpoint = $"{baseUrl}/hooks/{webHookId}?token={_options.Token}";

            _logger.LogInformation("Deleting WebHook {WebHookId} for {BlockchainType}", webHookId, blockchainType);

            var response = await _httpClient.DeleteAsync(endpoint);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                _logger.LogWarning("WebHook {WebHookId} not found for {BlockchainType}", webHookId, blockchainType);
                return false;
            }

            response.EnsureSuccessStatusCode();

            _logger.LogInformation("WebHook {WebHookId} deleted successfully for {BlockchainType}", webHookId, blockchainType);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting WebHook {WebHookId} for {BlockchainType}", webHookId, blockchainType);
            throw new Exception($"Failed to delete WebHook {webHookId} for {blockchainType}: {ex.Message}", ex);
        }
    }

    public async Task<bool> DeleteAllWebHooksAsync(BlockchainType blockchainType, CancellationToken ct = default)
    {
        try
        {
            var webHooks = await GetWebHooksAsync(blockchainType);
            var deletedCount = 0;

            foreach (var webHook in webHooks)
            {
                if (await DeleteWebHookAsync(blockchainType, webHook.Id))
                {
                    deletedCount++;
                }
            }

            _logger.LogInformation("Deleted {DeletedCount} WebHooks for {BlockchainType}", deletedCount, blockchainType);
            return deletedCount > 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting all WebHooks for {BlockchainType}", blockchainType);
            throw new Exception($"Failed to delete all WebHooks for {blockchainType}: {ex.Message}", ex);
        }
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
}
