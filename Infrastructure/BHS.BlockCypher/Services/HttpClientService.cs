using BHS.Application.Interfaces.Services;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace BHS.BlockCypher.Services;

public class HttpClientService : IHttpClientService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<HttpClientService> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    public HttpClientService(HttpClient httpClient, ILogger<HttpClientService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        };
    }

    public async Task<T?> GetAsync<T>(string endpoint, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            _logger.LogDebug("Making GET request to endpoint: {Endpoint}", endpoint);
            
            var response = await _httpClient.GetAsync(endpoint, cancellationToken);
            
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("HTTP request failed. Status: {StatusCode}, Endpoint: {Endpoint}", 
                    response.StatusCode, endpoint);
                return null;
            }

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var result = JsonSerializer.Deserialize<T>(content, _jsonOptions);
            
            _logger.LogDebug("Successfully deserialized response for endpoint: {Endpoint}", endpoint);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error making HTTP request to endpoint: {Endpoint}", endpoint);
            throw;
        }
    }

    public async Task<List<T>> GetListAsync<T>(string endpoint, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            _logger.LogDebug("Making GET request to endpoint: {Endpoint}", endpoint);
            
            var response = await _httpClient.GetAsync(endpoint, cancellationToken);
            
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("HTTP request failed. Status: {StatusCode}, Endpoint: {Endpoint}", 
                    response.StatusCode, endpoint);
                return new List<T>();
            }

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var result = JsonSerializer.Deserialize<List<T>>(content, _jsonOptions);
            
            _logger.LogDebug("Successfully deserialized {Count} items for endpoint: {Endpoint}", 
                result?.Count ?? 0, endpoint);
            return result ?? new List<T>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error making HTTP request to endpoint: {Endpoint}", endpoint);
            throw;
        }
    }
}
