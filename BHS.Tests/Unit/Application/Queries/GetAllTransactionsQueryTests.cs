using AutoMapper;
using BHS.Application.Blockchain.Models;
using BHS.Application.Blockchain.Queries;
using BHS.Application.Interfaces.Repositories;
using BHS.Domain.Entities.V2;
using BHS.Domain.Enums;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace BHS.Tests.Unit.Application.Queries;

public class GetAllTransactionsQueryTests
{
    private readonly Mock<ITransactionRepository> _mockTransactionRepository;
    private readonly Mock<IMapper> _mockMapper;
    private readonly Mock<ILogger<GetAllTransactionsQueryHandler>> _mockLogger;
    private readonly GetAllTransactionsQueryHandler _handler;

    public GetAllTransactionsQueryTests()
    {
        _mockTransactionRepository = new Mock<ITransactionRepository>();
        _mockMapper = new Mock<IMapper>();
        _mockLogger = new Mock<ILogger<GetAllTransactionsQueryHandler>>();

        _handler = new GetAllTransactionsQueryHandler(
            _mockTransactionRepository.Object,
            _mockMapper.Object,
            _mockLogger.Object);
    }

    [Fact]
    public async Task Handle_WithValidQuery_ShouldReturnTransactions()
    {
        // Arrange
        var query = new GetAllTransactionsQuery
        {
            SearchTerm = null,
            BlockchainType = null
        };

        var transactions = new List<TransactionEntity>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Hash = "tx1",
                BlockchainType = BlockchainType.Bitcoin,
                Timestamp = DateTime.UtcNow,
                TotalInput = 50000,
                TotalOutput = 49000,
                Fee = 1000,
                Size = 500
            },
            new()
            {
                Id = Guid.NewGuid(),
                Hash = "tx2",
                BlockchainType = BlockchainType.Bitcoin,
                Timestamp = DateTime.UtcNow.AddMinutes(10),
                TotalInput = 75000,
                TotalOutput = 73000,
                Fee = 2000,
                Size = 600
            }
        };

        var transactionModels = new List<TransactionModel>
        {
            new()
            {
                Id = transactions[0].Id,
                Hash = "tx1",
                BlockchainType = BlockchainType.Bitcoin,
                Timestamp = DateTime.UtcNow,
                TotalInput = 50000,
                TotalOutput = 49000,
                Fee = 1000,
                Size = 500
            },
            new()
            {
                Id = transactions[1].Id,
                Hash = "tx2",
                BlockchainType = BlockchainType.Bitcoin,
                Timestamp = DateTime.UtcNow.AddMinutes(10),
                TotalInput = 75000,
                TotalOutput = 73000,
                Fee = 2000,
                Size = 600
            }
        };

        _mockTransactionRepository
            .Setup(x => x.GetAllAsync(null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(transactions);

        _mockMapper
            .Setup(x => x.Map<IEnumerable<TransactionModel>>(transactions))
            .Returns(transactionModels);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.First().Hash.Should().Be("tx1");
        result.Last().Hash.Should().Be("tx2");
    }

    [Fact]
    public async Task Handle_WithSearchTerm_ShouldPassSearchTermToRepository()
    {
        // Arrange
        var query = new GetAllTransactionsQuery
        {
            SearchTerm = "tx1",
            BlockchainType = null
        };

        var transactions = new List<TransactionEntity>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Hash = "tx1",
                BlockchainType = BlockchainType.Bitcoin,
                Timestamp = DateTime.UtcNow,
                TotalInput = 50000,
                TotalOutput = 49000,
                Fee = 1000,
                Size = 500
            }
        };

        var transactionModels = new List<TransactionModel>
        {
            new()
            {
                Id = transactions[0].Id,
                Hash = "tx1",
                BlockchainType = BlockchainType.Bitcoin,
                Timestamp = DateTime.UtcNow,
                TotalInput = 50000,
                TotalOutput = 49000,
                Fee = 1000,
                Size = 500
            }
        };

        _mockTransactionRepository
            .Setup(x => x.GetAllAsync("tx1", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(transactions);

        _mockMapper
            .Setup(x => x.Map<IEnumerable<TransactionModel>>(transactions))
            .Returns(transactionModels);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(1);
        result.First().Hash.Should().Be("tx1");
    }

    [Fact]
    public async Task Handle_WithBlockchainType_ShouldPassBlockchainTypeToRepository()
    {
        // Arrange
        var query = new GetAllTransactionsQuery
        {
            SearchTerm = null,
            BlockchainType = "Bitcoin"
        };

        var transactions = new List<TransactionEntity>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Hash = "bitcoin-tx",
                BlockchainType = BlockchainType.Bitcoin,
                Timestamp = DateTime.UtcNow,
                TotalInput = 50000,
                TotalOutput = 49000,
                Fee = 1000,
                Size = 500
            }
        };

        var transactionModels = new List<TransactionModel>
        {
            new()
            {
                Id = transactions[0].Id,
                Hash = "bitcoin-tx",
                BlockchainType = BlockchainType.Bitcoin,
                Timestamp = DateTime.UtcNow,
                TotalInput = 50000,
                TotalOutput = 49000,
                Fee = 1000,
                Size = 500
            }
        };

        _mockTransactionRepository
            .Setup(x => x.GetAllAsync(null, "Bitcoin", It.IsAny<CancellationToken>()))
            .ReturnsAsync(transactions);

        _mockMapper
            .Setup(x => x.Map<IEnumerable<TransactionModel>>(transactions))
            .Returns(transactionModels);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(1);
        result.First().Hash.Should().Be("bitcoin-tx");
    }

    [Fact]
    public async Task Handle_WhenRepositoryThrowsException_ShouldPropagateException()
    {
        // Arrange
        var query = new GetAllTransactionsQuery
        {
            SearchTerm = null,
            BlockchainType = null
        };

        _mockTransactionRepository
            .Setup(x => x.GetAllAsync(null, null, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _handler.Handle(query, CancellationToken.None));
    }
}
