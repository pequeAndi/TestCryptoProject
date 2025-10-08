using BHS.Application.Interfaces.Repositories;
using BHS.Domain.Entities;
using BHS.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace BHS.Persistence.Repositories;

internal class BlockchainRepository(ApplicationDbContext context) : GenericRepository<BlockchainEntity>(context), IBlockchainRepository
{
    public async Task<PaginatedResult<BlockchainEntity>> GetWithPagination(HistoryFilter filter, CancellationToken ct)
    {
        var query = _dbSet.AsQueryable().AsNoTracking();

        if (filter.CreatedFrom != null)
        {
            query = query.Where(x => x.CreatedAt >= filter.CreatedFrom);
        }

        if (filter.CreatedTo != null)
        {
            query = query.Where(x => x.CreatedAt <= filter.CreatedTo);
        }

        if (filter.Type != null)
        {
            query = query.Where(x => x.BlockchainType == filter.Type);
        }
        
        var count = await query.CountAsync(ct);
        return new PaginatedResult<BlockchainEntity>
        {
            TotalCount = count,
            PageNumber = filter.PageNumber,
            PagesCount = (int)Math.Round((double)count / filter.PageSize, 0, MidpointRounding.ToPositiveInfinity),
            Result = await _dbSet.OrderByDescending(x => x.CreatedAt)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync(ct),
        };
    }
}