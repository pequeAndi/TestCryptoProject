using System.Transactions;
using BHS.Domain.Entities.V2;
using BHS.Domain.Enums;

namespace BHS.Application.Interfaces.Repositories;

public interface ITransactionRepository : IGenericRepository<TransactionEntity>
{
    Task<TransactionEntity?> GetByHashAsync(string hash);
    Task<IEnumerable<TransactionEntity>> GetByBlockIdAsync(Guid blockId);
    Task<int> CountByBlockIdAsync(Guid blockId);
    Task<IEnumerable<TransactionEntity>> GetByBlockchainTypeAsync(BlockchainType blockchainType, int skip = 0, int take = 100);
    Task<IEnumerable<TransactionEntity>> GetLatestTransactionsAsync(BlockchainType blockchainType, int count = 10);
    Task<IEnumerable<TransactionEntity>> GetAllAsync(string? searchTerm, string? blockchainType, CancellationToken ct);
}