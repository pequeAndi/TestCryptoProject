using BHS.Application.BlockCypher.WebHooks.Models;
using BHS.Domain.Enums;

namespace BHS.Application.Interfaces.Services;

public interface IWebHookService
{
    Task<WebHookEventModel?> CreateWebHookAsync(BlockchainType blockchainType, CreateWebHookModel request, CancellationToken ct = default);
    Task<IEnumerable<WebHookEventModel>> GetWebHooksAsync(BlockchainType blockchainType, CancellationToken ct = default);
    Task<WebHookEventModel?> GetWebHookAsync(BlockchainType blockchainType, string webHookId, CancellationToken ct = default);
    Task<bool> DeleteWebHookAsync(BlockchainType blockchainType, string webHookId, CancellationToken ct = default);
    Task<bool> DeleteAllWebHooksAsync(BlockchainType blockchainType, CancellationToken ct = default);
}