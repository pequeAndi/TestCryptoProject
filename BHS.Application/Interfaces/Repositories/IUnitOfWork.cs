using BHS.Domain.Entities.V2;

namespace BHS.Application.Interfaces.Repositories;

public interface IUnitOfWork : IDisposable
{
    IBlockRepository Blocks { get; }
    ITransactionRepository Transactions { get; }
    IGenericRepository<TransactionInputEntity> TransactionInputs { get; }
    IGenericRepository<TransactionOutputEntity> TransactionOutputs { get; }
    Task BeginTransactionAsync(CancellationToken ct = default);
    Task CommitAsync(CancellationToken ct = default);
    Task RollbackAsync(CancellationToken ct = default);

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
