using BHS.Domain.Entities;
using BHS.Domain.Entities.V2;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace BHS.Persistence.Context;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<BlockEntity> Blocks { get; set; }
    public DbSet<TransactionEntity> Transactions { get; set; }
    public DbSet<TransactionInputEntity> TransactionInputs { get; set; }
    public DbSet<TransactionOutputEntity> TransactionOutputs { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<BlockEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.BlockchainType)
                .HasConversion<int>();
            
            entity.Property(e => e.Hash)
                .IsRequired()
                .HasMaxLength(64);
            entity.Property(e => e.PreviousBlockHash)
                .HasMaxLength(64);
            entity.Property(e => e.MerkleRoot)
                .HasMaxLength(64);
            entity.Property(e => e.Bits)
                .HasMaxLength(20);
            
            entity.Property(e => e.TotalFees)
                .HasPrecision(18, 8);

            entity.HasIndex(e => e.BlockchainType);
            entity.HasIndex(e => e.Hash).IsUnique();
            entity.HasIndex(e => e.Height);
            entity.HasIndex(e => e.Timestamp);
            entity.HasIndex(e => e.PreviousBlockHash);
            entity.HasIndex(e => new { e.BlockchainType, e.Height }).IsUnique();
            entity.HasIndex(e => new { e.BlockchainType, e.Hash });
            entity.HasIndex(e => new { e.BlockchainType, e.Timestamp });
            
            entity.ToTable("Blocks");
        });
        
        modelBuilder.Entity<TransactionEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.BlockchainType)
                .HasConversion<int>();
            
            entity.Property(e => e.Hash)
                .IsRequired()
                .HasMaxLength(64);
            entity.Property(e => e.LockTime)
                .HasMaxLength(50);
            entity.Property(e => e.ReceiveCount)
                .HasMaxLength(50);
            entity.Property(e => e.ChangeAddress)
                .HasMaxLength(100);
            entity.Property(e => e.DoubleOf)
                .HasMaxLength(64);
            entity.Property(e => e.DataProtocol)
                .HasMaxLength(50);
            entity.Property(e => e.Hex)
                .HasMaxLength(10000);
            entity.Property(e => e.NextInputs)
                .HasMaxLength(500);
            entity.Property(e => e.NextOutputs)
                .HasMaxLength(500);
            
            entity.Property(e => e.TotalInput)
                .HasPrecision(18, 8);
            entity.Property(e => e.TotalOutput)
                .HasPrecision(18, 8);
            entity.Property(e => e.Fee)
                .HasPrecision(18, 8);
            entity.Property(e => e.Confidence)
                .HasPrecision(5, 4);
            
            entity.HasIndex(e => e.BlockchainType);
            entity.HasIndex(e => e.Hash).IsUnique();
            entity.HasIndex(e => e.BlockId);
            entity.HasIndex(e => e.Timestamp);
            entity.HasIndex(e => new { e.BlockchainType, e.Hash });
            entity.HasIndex(e => new { e.BlockId, e.Timestamp });
            entity.HasIndex(e => new { e.BlockchainType, e.Timestamp });
            
            entity.HasOne(e => e.Block)
                .WithMany(b => b.Transactions)
                .HasForeignKey(e => e.BlockId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.ToTable("Transactions");
        });

        modelBuilder.Entity<TransactionInputEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.PreviousOutputTxHash)
                .HasMaxLength(64);
            entity.Property(e => e.ScriptSig)
                .HasMaxLength(2000);
            entity.Property(e => e.ScriptSigAsm)
                .HasMaxLength(4000);
            entity.Property(e => e.Addresses)
                .HasMaxLength(1000);
            entity.Property(e => e.ScriptType)
                .HasMaxLength(50);
            entity.Property(e => e.WalletName)
                .HasMaxLength(100);
            entity.Property(e => e.WalletToken)
                .HasMaxLength(200);
            
            entity.Property(e => e.Witness)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<string[]>(v, (JsonSerializerOptions?)null) ?? Array.Empty<string>());
            
            entity.Property(e => e.Value)
                .HasPrecision(18, 8);
            
            entity.HasIndex(e => e.TransactionId);
            entity.HasIndex(e => e.PreviousOutputTxHash);
            entity.HasIndex(e => new { e.TransactionId, e.PreviousOutputTxHash, e.PreviousOutputIndex });
            
            entity.HasOne(e => e.Transaction)
                .WithMany(t => t.Inputs)
                .HasForeignKey(e => e.TransactionId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.ToTable("TransactionInputs");
        });

        modelBuilder.Entity<TransactionOutputEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.ScriptPubKey)
                .HasMaxLength(2000);
            entity.Property(e => e.ScriptPubKeyAsm)
                .HasMaxLength(4000);
            entity.Property(e => e.ScriptPubKeyType)
                .HasMaxLength(50);
            entity.Property(e => e.DataHex)
                .HasMaxLength(10000);
            entity.Property(e => e.DataString)
                .HasMaxLength(5000);
            entity.Property(e => e.SpentBy)
                .HasMaxLength(64);
            
            entity.Property(e => e.Addresses)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<string[]>(v, (JsonSerializerOptions?)null) ?? Array.Empty<string>());
            
            entity.Property(e => e.Value)
                .HasPrecision(18, 8);
            
            entity.HasIndex(e => e.TransactionId);
            entity.HasIndex(e => e.SpentBy);
            entity.HasIndex(e => new { e.TransactionId, e.Index });
            entity.HasIndex(e => new { e.TransactionId, e.Spent });
            
            entity.HasOne(e => e.Transaction)
                .WithMany(t => t.Outputs)
                .HasForeignKey(e => e.TransactionId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.ToTable("TransactionOutputs");
        });
    }
}