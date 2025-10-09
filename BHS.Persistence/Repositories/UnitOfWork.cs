using BHS.Application.Interfaces.Repositories;
using BHS.Domain.Entities.V2;
using BHS.Persistence.Context;
using Microsoft.EntityFrameworkCore.Storage;

namespace BHS.Persistence.Repositories;

internal class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;
    public IBlockRepository Blocks { get; }
    public ITransactionRepository Transactions { get; }
    public IGenericRepository<TransactionInputEntity> TransactionInputs { get; }
    public IGenericRepository<TransactionOutputEntity> TransactionOutputs { get; }
    
    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Blocks = new BlockRepository(context);
        Transactions = new TransactionRepository(context);
        TransactionInputs = new GenericRepository<TransactionInputEntity>(context);
        TransactionOutputs = new GenericRepository<TransactionOutputEntity>(context);
    }
    
    public async Task BeginTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction != null)
            return;

        _transaction = await _context.Database.BeginTransactionAsync(ct);
    }
    
    public async Task CommitAsync(CancellationToken ct = default)
    {
        try
        {
            await _context.SaveChangesAsync(ct);
            if (_transaction != null)
                await _transaction.CommitAsync(ct);
        }
        catch
        {
            await RollbackAsync(ct);
            throw;
        }
        finally
        {
            await DisposeTransactionAsync();
        }
    }
    
    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
    public async Task RollbackAsync(CancellationToken ct = default)
    {
        if (_transaction != null)
            await _transaction.RollbackAsync(ct);

        await DisposeTransactionAsync();
    }
    
    private async Task DisposeTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }
}