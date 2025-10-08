using BHS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace BHS.Persistence.Infrastructure.Interceptors;

public sealed class EntityDateTrackingInterceptor : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        var entries = eventData.Context!.ChangeTracker
            .Entries()
            .Where(x => x.Entity is BaseEntity)
            .ToList();

        foreach (var entry in entries)
        {
            var now = DateTime.UtcNow;
            var auditable = entry.Entity as BaseEntity;

            if (entry.State == EntityState.Added)
            {
                auditable!.CreatedAt = now;
            }
        }
        
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }
}