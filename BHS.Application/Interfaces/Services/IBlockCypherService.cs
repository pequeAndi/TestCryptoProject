using BHS.Application.DTOs.BlockCypher;

namespace BHS.Application.Interfaces.Services;

public interface IBlockCypherService
{
    Task<BlockCypherAddressDto?> GetAddressInfoAsync(string address, CancellationToken cancellationToken = default);
    Task<BlockCypherBlockDto?> GetBlockInfoAsync(int blockHeight, CancellationToken cancellationToken = default);
    Task<BlockCypherBlockDto?> GetBlockInfoAsync(string blockHash, CancellationToken cancellationToken = default);
    Task<List<BlockCypherTransactionDto>> GetAddressTransactionsAsync(string address, int limit = 50, CancellationToken cancellationToken = default);
}
