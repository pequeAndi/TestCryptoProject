using BHS.Domain.Entities;

namespace BHS.Application.Interfaces.Repositories;

public interface IBlockchainRepository : IGenericRepository<BlockchainEntity>
{
    Task<PaginatedResult<BlockchainEntity>> GetWithPagination(HistoryFilter filter, CancellationToken ct);
}
