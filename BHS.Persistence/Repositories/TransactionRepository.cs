using BHS.Application.Interfaces.Repositories;
using BHS.Domain.Entities.V2;
using BHS.Domain.Enums;
using BHS.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace BHS.Persistence.Repositories;

public sealed class TransactionRepository(ApplicationDbContext context) : GenericRepository<TransactionEntity>(context), ITransactionRepository
{
    public async Task<TransactionEntity?> GetByHashAsync(string hash)
    {
        return await _dbSet
            .Include(t => t.Inputs)
            .Include(t => t.Outputs)
            .Include(t => t.Block)
            .FirstOrDefaultAsync(t => t.Hash == hash);
    }

    public async Task<IEnumerable<TransactionEntity>> GetByBlockIdAsync(Guid blockId)
    {
        return await _dbSet
            .Include(t => t.Inputs)
            .Include(t => t.Outputs)
            .Where(t => t.BlockId == blockId)
            .OrderBy(t => t.Timestamp)
            .ToListAsync();
    }

    public async Task<int> CountByBlockIdAsync(Guid blockId)
    {
        return await _dbSet
            .CountAsync(t => t.BlockId == blockId);
    }

    public async Task<IEnumerable<TransactionEntity>> GetByBlockchainTypeAsync(BlockchainType blockchainType, int skip = 0, int take = 100)
    {
        return await _dbSet
            .Include(t => t.Block)
            .Where(t => t.BlockchainType == blockchainType)
            .OrderByDescending(t => t.Timestamp)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    public async Task<IEnumerable<TransactionEntity>> GetLatestTransactionsAsync(BlockchainType blockchainType, int count = 10)
    {
        return await _dbSet
            .Include(t => t.Block)
            .Where(t => t.BlockchainType == blockchainType)
            .OrderByDescending(t => t.Timestamp)
            .Take(count)
            .ToListAsync();
    }
}