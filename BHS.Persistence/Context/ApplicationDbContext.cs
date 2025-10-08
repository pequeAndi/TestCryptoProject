using BHS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BHS.Persistence.Context;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<BlockchainEntity> Blockchain { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<BlockchainEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.BlockchainType)
                .HasConversion<int>();
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.Hash)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.LatestUrl)
                .HasMaxLength(500);
            entity.Property(e => e.PreviousHash)
                .HasMaxLength(100);
            entity.Property(e => e.PreviousUrl)
                .HasMaxLength(500);
            entity.Property(e => e.LastForkHash)
                .HasMaxLength(100);
            
            entity.HasIndex(e => e.BlockchainType);
            entity.HasIndex(e => e.CreatedAt);
            entity.HasIndex(e => new { e.BlockchainType, e.CreatedAt });
        });
    }
}