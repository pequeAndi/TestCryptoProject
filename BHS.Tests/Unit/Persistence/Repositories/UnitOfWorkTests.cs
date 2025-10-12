using BHS.Application.Interfaces.Repositories;
using BHS.Domain.Entities;
using BHS.Domain.Entities.V2;
using BHS.Domain.Enums;
using BHS.Persistence.Context;
using BHS.Persistence.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace BHS.Tests.Unit.Persistence.Repositories;

public class UnitOfWorkTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly UnitOfWork _unitOfWork;

    public UnitOfWorkTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _unitOfWork = new UnitOfWork(_context);
    }

    [Fact]
    public void Blocks_ShouldReturnBlockRepository()
    {
        // Act
        var result = _unitOfWork.Blocks;

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<BlockRepository>();
    }

    [Fact]
    public void Transactions_ShouldReturnTransactionRepository()
    {
        // Act
        var result = _unitOfWork.Transactions;

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<TransactionRepository>();
    }

    [Fact]
    public void TransactionInputs_ShouldReturnGenericRepository()
    {
        // Act
        var result = _unitOfWork.TransactionInputs;

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<GenericRepository<TransactionInputEntity>>();
    }

    [Fact]
    public void TransactionOutputs_ShouldReturnGenericRepository()
    {
        // Act
        var result = _unitOfWork.TransactionOutputs;

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<GenericRepository<TransactionOutputEntity>>();
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldReturnNumberOfAffectedRows()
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

        // Act
        var result = await _unitOfWork.SaveChangesAsync(CancellationToken.None);

        // Assert
        result.Should().Be(1);
    }

    // Note: Transaction tests are skipped for InMemory database as it doesn't support transactions

    [Fact]
    public void Dispose_ShouldNotThrowException()
    {
        // Act & Assert
        _unitOfWork.Invoking(x => x.Dispose())
            .Should().NotThrow();
    }

    public void Dispose()
    {
        _unitOfWork?.Dispose();
        _context?.Dispose();
    }
}
