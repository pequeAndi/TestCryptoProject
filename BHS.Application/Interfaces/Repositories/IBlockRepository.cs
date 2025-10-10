using BHS.Domain.Entities;
using BHS.Domain.Entities.V2;
using BHS.Domain.Enums;

namespace BHS.Application.Interfaces.Repositories;

public interface IBlockRepository : IGenericRepository<BlockEntity>
{
    Task<BlockEntity?> GetByHashAsync(string hash, CancellationToken ct);
    Task<BlockEntity?> GetByHeightAsync(BlockchainType blockchainType, int height, CancellationToken ct);
    Task<BlockEntity?> GetLatestByBlockchainTypeAsync(BlockchainType blockchainType, CancellationToken ct);
    Task<IEnumerable<BlockEntity>> GetByBlockchainTypeAsync(BlockchainType blockchainType, CancellationToken ct, int skip = 0, int take = 100);
    Task<IEnumerable<BlockEntity>> GetLatestBlocksAsync(BlockchainType blockchainType, CancellationToken ct, int count = 10);
    Task<PaginatedResult<BlockEntity>> GetPaginatedAsync(int pageNumber, int pageSize, string? searchTerm, string? blockchainType, CancellationToken ct);
    Task<IEnumerable<BlockEntity>> GetAllAsync(string? searchTerm, string? blockchainType, CancellationToken ct);
}