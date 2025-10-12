using BHS.Domain.Entities;
using BHS.Domain.Entities.V2;
using BHS.Domain.Enums;
using BHS.Persistence.Context;
using BHS.Persistence.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace BHS.Tests.Unit.Persistence.Repositories;

public class BlockRepositoryTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly BlockRepository _repository;

    public BlockRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _repository = new BlockRepository(_context);
    }

    [Fact]
    public async Task GetByHashAsync_WhenBlockExists_ShouldReturnBlock()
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
        var result = await _repository.GetByHashAsync("test-hash", CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Hash.Should().Be("test-hash");
        result.Height.Should().Be(800000);
        result.BlockchainType.Should().Be(BlockchainType.Bitcoin);
    }

    [Fact]
    public async Task GetByHashAsync_WhenBlockDoesNotExist_ShouldReturnNull()
    {
        // Act
        var result = await _repository.GetByHashAsync("non-existent-hash", CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByHeightAsync_WhenBlockExists_ShouldReturnBlock()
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
        var result = await _repository.GetByHeightAsync(BlockchainType.Bitcoin, 800000, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Height.Should().Be(800000);
        result.BlockchainType.Should().Be(BlockchainType.Bitcoin);
    }

    [Fact]
    public async Task GetByHeightAsync_WhenBlockDoesNotExist_ShouldReturnNull()
    {
        // Act
        var result = await _repository.GetByHeightAsync(BlockchainType.Bitcoin, 999999, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetLatestByBlockchainTypeAsync_ShouldReturnLatestBlock()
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
                Timestamp = DateTime.UtcNow.AddMinutes(-10),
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
                Timestamp = DateTime.UtcNow,
                Nonce = 12346,
                Size = 1100,
                TransactionCount = 3
            },
            new()
            {
                Id = Guid.NewGuid(),
                Hash = "block3",
                Height = 800002,
                BlockchainType = BlockchainType.Ethereum,
                MerkleRoot = "merkle3",
                Timestamp = DateTime.UtcNow.AddMinutes(5),
                Nonce = 12347,
                Size = 1200,
                TransactionCount = 7
            }
        };

        _context.Blocks.AddRange(blocks);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetLatestByBlockchainTypeAsync(BlockchainType.Bitcoin, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Height.Should().Be(800001);
        result.Hash.Should().Be("block2");
    }

    [Fact]
    public async Task GetByBlockchainTypeAsync_ShouldReturnBlocksForSpecificBlockchain()
    {
        // Arrange
        var blocks = new List<BlockEntity>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Hash = "bitcoin1",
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
                Hash = "bitcoin2",
                Height = 800001,
                BlockchainType = BlockchainType.Bitcoin,
                MerkleRoot = "merkle2",
                Timestamp = DateTime.UtcNow.AddMinutes(10),
                Nonce = 12346,
                Size = 1100,
                TransactionCount = 3
            },
            new()
            {
                Id = Guid.NewGuid(),
                Hash = "ethereum1",
                Height = 18000000,
                BlockchainType = BlockchainType.Ethereum,
                MerkleRoot = "merkle3",
                Timestamp = DateTime.UtcNow.AddMinutes(5),
                Nonce = 12347,
                Size = 1200,
                TransactionCount = 7
            }
        };

        _context.Blocks.AddRange(blocks);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByBlockchainTypeAsync(BlockchainType.Bitcoin, CancellationToken.None, 0, 10);

        // Assert
        result.Should().HaveCount(2);
        result.All(b => b.BlockchainType == BlockchainType.Bitcoin).Should().BeTrue();
        result.Should().BeInDescendingOrder(b => b.Height);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
