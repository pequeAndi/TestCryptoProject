using BHS.Domain.Entities;
using BHS.Domain.Entities.V2;
using BHS.Domain.Enums;

namespace BHS.Application.Interfaces.Repositories;

public interface IBlockRepository : IGenericRepository<BlockEntity>
{
    Task<BlockEntity?> GetByHashAsync(string hash);
    Task<BlockEntity?> GetByHeightAsync(BlockchainType blockchainType, int height);
    Task<BlockEntity?> GetLatestByBlockchainTypeAsync(BlockchainType blockchainType);
    Task<IEnumerable<BlockEntity>> GetByBlockchainTypeAsync(BlockchainType blockchainType, int skip = 0, int take = 100);
    Task<IEnumerable<BlockEntity>> GetLatestBlocksAsync(BlockchainType blockchainType, int count = 10);
}