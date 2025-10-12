using BHS.Domain.Entities;
using BHS.Domain.Entities.V2;
using BHS.Domain.Enums;
using BHS.Persistence.Context;
using BHS.Persistence.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace BHS.Tests.Unit.Persistence.Repositories;

public class GenericRepositoryTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly GenericRepository<BlockEntity> _repository;

    public GenericRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _repository = new GenericRepository<BlockEntity>(_context);
    }

    [Fact]
    public async Task GetByIdAsync_WhenEntityExists_ShouldReturnEntity()
    {
        // Arrange
        var block = new BlockEntity
        {
            Id = Guid.NewGuid(),
            Hash = "test-hash",
            Height = 800000,
            BlockchainType = BlockchainType.Bitcoin,
            MerkleRoot = "merkle-root",
            Timestamp = DateTime.UtcNow,
            Nonce = 12345,
            Size = 1000,
            TransactionCount = 5
        };

        _context.Blocks.Add(block);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByIdAsync(block.Id, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(block.Id);
        result.Hash.Should().Be("test-hash");
    }

    [Fact]
    public async Task GetByIdAsync_WhenEntityDoesNotExist_ShouldReturnNull()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var result = await _repository.GetByIdAsync(nonExistentId, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllEntities()
    {
        // Arrange
        var blocks = new List<BlockEntity>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Hash = "block1",
                Height = 800000,
                BlockchainType = BlockchainType.Bitcoin,
                MerkleRoot = "merkle1",
                Timestamp = DateTime.UtcNow,
                Nonce = 12345,
                Size = 1000,
                TransactionCount = 5
            },
            new()
            {
                Id = Guid.NewGuid(),
                Hash = "block2",
                Height = 800001,
                BlockchainType = BlockchainType.Bitcoin,
                MerkleRoot = "merkle2",
                Timestamp = DateTime.UtcNow.AddMinutes(10),
                Nonce = 12346,
                Size = 1100,
                TransactionCount = 3
            }
        };

        _context.Blocks.AddRange(blocks);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllAsync(CancellationToken.None);

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(b => b.Hash == "block1");
        result.Should().Contain(b => b.Hash == "block2");
    }

    [Fact]
    public async Task FindAsync_WithPredicate_ShouldReturnMatchingEntities()
    {
        // Arrange
        var blocks = new List<BlockEntity>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Hash = "bitcoin-block",
                Height = 800000,
                BlockchainType = BlockchainType.Bitcoin,
                MerkleRoot = "merkle1",
                Timestamp = DateTime.UtcNow,
                Nonce = 12345,
                Size = 1000,
                TransactionCount = 5
            },
            new()
            {
                Id = Guid.NewGuid(),
                Hash = "ethereum-block",
                Height = 18000000,
                BlockchainType = BlockchainType.Ethereum,
                MerkleRoot = "merkle2",
                Timestamp = DateTime.UtcNow.AddMinutes(10),
                Nonce = 12346,
                Size = 1100,
                TransactionCount = 3
            }
        };

        _context.Blocks.AddRange(blocks);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.FindAsync(b => b.BlockchainType == BlockchainType.Bitcoin, CancellationToken.None);

        // Assert
        result.Should().HaveCount(1);
        result.First().Hash.Should().Be("bitcoin-block");
    }

    [Fact]
    public async Task AddAsync_ShouldAddEntityToDatabase()
    {
        // Arrange
        var block = new BlockEntity
        {
            Id = Guid.NewGuid(),
            Hash = "new-block",
            Height = 800000,
            BlockchainType = BlockchainType.Bitcoin,
            MerkleRoot = "merkle-root",
            Timestamp = DateTime.UtcNow,
            Nonce = 12345,
            Size = 1000,
            TransactionCount = 5
        };

        // Act
        var result = await _repository.AddAsync(block, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(block.Id);
        
        var savedBlock = await _context.Blocks.FindAsync(block.Id);
        savedBlock.Should().NotBeNull();
        savedBlock!.Hash.Should().Be("new-block");
    }

    [Fact]
    public async Task AddRangeAsync_ShouldAddMultipleEntitiesToDatabase()
    {
        // Arrange
        var blocks = new List<BlockEntity>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Hash = "block1",
                Height = 800000,
                BlockchainType = BlockchainType.Bitcoin,
                MerkleRoot = "merkle1",
                Timestamp = DateTime.UtcNow,
                Nonce = 12345,
                Size = 1000,
                TransactionCount = 5
            },
            new()
            {
                Id = Guid.NewGuid(),
                Hash = "block2",
                Height = 800001,
                BlockchainType = BlockchainType.Bitcoin,
                MerkleRoot = "merkle2",
                Timestamp = DateTime.UtcNow.AddMinutes(10),
                Nonce = 12346,
                Size = 1100,
                TransactionCount = 3
            }
        };

        // Act
        var result = await _repository.AddRangeAsync(blocks, CancellationToken.None);
        await _context.SaveChangesAsync();

        // Assert
        result.Should().HaveCount(2);
        
        var savedBlocks = await _context.Blocks.ToListAsync();
        savedBlocks.Should().HaveCount(2);
        savedBlocks.Should().Contain(b => b.Hash == "block1");
        savedBlocks.Should().Contain(b => b.Hash == "block2");
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateEntityInDatabase()
    {
        // Arrange
        var block = new BlockEntity
        {
            Id = Guid.NewGuid(),
            Hash = "original-hash",
            Height = 800000,
            BlockchainType = BlockchainType.Bitcoin,
            MerkleRoot = "merkle-root",
            Timestamp = DateTime.UtcNow,
            Nonce = 12345,
            Size = 1000,
            TransactionCount = 5
        };

        _context.Blocks.Add(block);
        await _context.SaveChangesAsync();

        // Act
        block.Hash = "updated-hash";
        await _repository.UpdateAsync(block, CancellationToken.None);

        // Assert
        var updatedBlock = await _context.Blocks.FindAsync(block.Id);
        updatedBlock.Should().NotBeNull();
        updatedBlock!.Hash.Should().Be("updated-hash");
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveEntityFromDatabase()
    {
        // Arrange
        var block = new BlockEntity
        {
            Id = Guid.NewGuid(),
            Hash = "block-to-delete",
            Height = 800000,
            BlockchainType = BlockchainType.Bitcoin,
            MerkleRoot = "merkle-root",
            Timestamp = DateTime.UtcNow,
            Nonce = 12345,
            Size = 1000,
            TransactionCount = 5
        };

        _context.Blocks.Add(block);
        await _context.SaveChangesAsync();

        // Act
        await _repository.DeleteAsync(block.Id, CancellationToken.None);
        await _context.SaveChangesAsync();

        // Assert
        var deletedBlock = await _context.Blocks.FindAsync(block.Id);
        deletedBlock.Should().BeNull();
    }

    [Fact]
    public async Task CountAsync_ShouldReturnCorrectCount()
    {
        // Arrange
        var blocks = new List<BlockEntity>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Hash = "block1",
                Height = 800000,
                BlockchainType = BlockchainType.Bitcoin,
                MerkleRoot = "merkle1",
                Timestamp = DateTime.UtcNow,
                Nonce = 12345,
                Size = 1000,
                TransactionCount = 5
            },
            new()
            {
                Id = Guid.NewGuid(),
                Hash = "block2",
                Height = 800001,
                BlockchainType = BlockchainType.Bitcoin,
                MerkleRoot = "merkle2",
                Timestamp = DateTime.UtcNow.AddMinutes(10),
                Nonce = 12346,
                Size = 1100,
                TransactionCount = 3
            }
        };

        _context.Blocks.AddRange(blocks);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.CountAsync(CancellationToken.None);

        // Assert
        result.Should().Be(2);
    }

    [Fact]
    public async Task ExistsAsync_WhenEntityExists_ShouldReturnTrue()
    {
        // Arrange
        var block = new BlockEntity
        {
            Id = Guid.NewGuid(),
            Hash = "existing-block",
            Height = 800000,
            BlockchainType = BlockchainType.Bitcoin,
            MerkleRoot = "merkle-root",
            Timestamp = DateTime.UtcNow,
            Nonce = 12345,
            Size = 1000,
            TransactionCount = 5
        };

        _context.Blocks.Add(block);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.ExistsAsync(block.Id, CancellationToken.None);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task ExistsAsync_WhenEntityDoesNotExist_ShouldReturnFalse()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var result = await _repository.ExistsAsync(nonExistentId, CancellationToken.None);

        // Assert
        result.Should().BeFalse();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
