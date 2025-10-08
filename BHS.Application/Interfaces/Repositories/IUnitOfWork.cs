namespace BHS.Application.Interfaces.Repositories;

public interface IUnitOfWork : IDisposable
{
    IBlockchainRepository Blockchain { get; }

    Task BeginTransactionAsync(CancellationToken ct);
    Task CommitAsync(CancellationToken ct);
    Task RollbackAsync(CancellationToken ct);

    Task<int> SaveChangesAsync(CancellationToken ct);
}
