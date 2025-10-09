using BHS.Application.Interfaces.Repositories;
using BHS.Domain.Entities.V2;
using BHS.Domain.Enums;
using BHS.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace BHS.Persistence.Repositories;

public sealed class BlockRepository(ApplicationDbContext context) : GenericRepository<BlockEntity>(context), IBlockRepository
{
    public async Task<BlockEntity?> GetByHashAsync(string hash)
    {
        return await _dbSet
            .Include(b => b.Transactions)
            .FirstOrDefaultAsync(b => b.Hash == hash);
    }

    public async Task<BlockEntity?> GetByHeightAsync(BlockchainType blockchainType, int height)
    {
        return await _dbSet
            .Include(b => b.Transactions)
            .FirstOrDefaultAsync(b => b.BlockchainType == blockchainType && b.Height == height);
    }

    public async Task<IEnumerable<BlockEntity>> GetByBlockchainTypeAsync(BlockchainType blockchainType, int skip = 0, int take = 100)
    {
        return await _dbSet
            .Where(b => b.BlockchainType == blockchainType)
            .OrderByDescending(b => b.Height)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    public async Task<BlockEntity?> GetLatestByBlockchainTypeAsync(BlockchainType blockchainType)
    {
        return await _dbSet
            .Where(b => b.BlockchainType == blockchainType)
            .OrderByDescending(b => b.Height)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<BlockEntity>> GetLatestBlocksAsync(BlockchainType blockchainType, int count = 10)
    {
        return await _dbSet
            .Where(b => b.BlockchainType == blockchainType)
            .OrderByDescending(b => b.Height)
            .Take(count)
            .ToListAsync();
    }
}