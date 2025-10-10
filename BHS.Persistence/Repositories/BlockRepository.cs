using BHS.Application.Interfaces.Repositories;
using BHS.Domain.Entities;
using BHS.Domain.Entities.V2;
using BHS.Domain.Enums;
using BHS.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace BHS.Persistence.Repositories;

public sealed class BlockRepository(ApplicationDbContext context) : GenericRepository<BlockEntity>(context), IBlockRepository
{
    public async Task<BlockEntity?> GetByHashAsync(string hash, CancellationToken ct)
    {
        return await _dbSet
            .Include(b => b.Transactions)
            .FirstOrDefaultAsync(b => b.Hash == hash, ct);
    }

    public async Task<BlockEntity?> GetByHeightAsync(BlockchainType blockchainType, int height, CancellationToken ct)
    {
        return await _dbSet
            .Include(b => b.Transactions)
            .FirstOrDefaultAsync(b => b.BlockchainType == blockchainType && b.Height == height, ct);
    }

    public async Task<IEnumerable<BlockEntity>> GetByBlockchainTypeAsync(BlockchainType blockchainType, CancellationToken ct, int skip = 0, int take = 100)
    {
        return await _dbSet
            .Where(b => b.BlockchainType == blockchainType)
            .OrderByDescending(b => b.Height)
            .Skip(skip)
            .Take(take)
            .ToListAsync(ct);
    }

    public async Task<BlockEntity?> GetLatestByBlockchainTypeAsync(BlockchainType blockchainType, CancellationToken ct)
    {
        return await _dbSet
            .Where(b => b.BlockchainType == blockchainType)
            .OrderByDescending(b => b.Height)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<IEnumerable<BlockEntity>> GetLatestBlocksAsync(BlockchainType blockchainType, CancellationToken ct, int count = 10)
    {
        return await _dbSet
            .Where(b => b.BlockchainType == blockchainType)
            .OrderByDescending(b => b.Height)
            .Take(count)
            .ToListAsync(ct);
    }

    public async Task<PaginatedResult<BlockEntity>> GetPaginatedAsync(int pageNumber, int pageSize, string? searchTerm, string? blockchainType, CancellationToken ct)
    {
        var query = _dbSet
            .Include(b => b.Transactions)
            .AsQueryable();

        if (!string.IsNullOrEmpty(blockchainType) && Enum.TryParse<BlockchainType>(blockchainType, true, out var parsedBlockchainType))
        {
            query = query.Where(b => b.BlockchainType == parsedBlockchainType);
        }

        if (!string.IsNullOrEmpty(searchTerm))
        {
            query = query.Where(b => 
                b.Hash.Contains(searchTerm) || 
                b.Height.ToString().Contains(searchTerm) ||
                b.MerkleRoot.Contains(searchTerm));
        }

        var totalCount = await query.CountAsync(ct);
        var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

        var result = await query
            .OrderByDescending(b => b.Height)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PaginatedResult<BlockEntity>
        {
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PagesCount = totalPages,
            Result = result
        };
    }

    public async Task<IEnumerable<BlockEntity>> GetAllAsync(string? searchTerm, string? blockchainType, CancellationToken ct)
    {
        var query = _dbSet
            .Include(b => b.Transactions)
            .AsQueryable();

        if (!string.IsNullOrEmpty(blockchainType) && Enum.TryParse<BlockchainType>(blockchainType, true, out var parsedBlockchainType))
        {
            query = query.Where(b => b.BlockchainType == parsedBlockchainType);
        }

        if (!string.IsNullOrEmpty(searchTerm))
        {
            query = query.Where(b => 
                b.Hash.Contains(searchTerm) || 
                b.Height.ToString().Contains(searchTerm) ||
                b.MerkleRoot.Contains(searchTerm));
        }

        return await query
            .OrderByDescending(b => b.Height)
            .ToListAsync(ct);
    }
}