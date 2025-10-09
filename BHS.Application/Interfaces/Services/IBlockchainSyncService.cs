using BHS.Application.BlockCypher.Models;
using BHS.Domain.Enums;

namespace BHS.Application.Interfaces.Services;

public interface IBlockchainSyncService
{
    Task<SyncResult> SyncBlockchainAsync(BlockchainType blockchainType, CancellationToken cancellationToken = default);
    Task<SyncResult> SyncHistoricalBlocksAsync(BlockchainType blockchainType, int fromHeight, int toHeight, CancellationToken cancellationToken = default);
    Task<SyncResult> SyncTransactionsForExistingBlocksAsync(BlockchainType blockchainType, CancellationToken cancellationToken = default);
}
