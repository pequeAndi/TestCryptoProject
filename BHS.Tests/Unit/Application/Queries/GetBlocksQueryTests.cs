using AutoMapper;
using BHS.Application.Blockchain.Models;
using BHS.Application.Blockchain.Queries;
using BHS.Application.History.Models;
using BHS.Application.Interfaces.Repositories;
using BHS.Domain.Entities;
using BHS.Domain.Entities.V2;
using BHS.Domain.Enums;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace BHS.Tests.Unit.Application.Queries;

public class GetBlocksQueryTests
{
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly Mock<IBlockRepository> _mockBlockRepository;
    private readonly Mock<IMapper> _mockMapper;
    private readonly Mock<ILogger<GetBlocksQueryHandler>> _mockLogger;
    private readonly GetBlocksQueryHandler _handler;

    public GetBlocksQueryTests()
    {
        _mockUnitOfWork = new Mock<IUnitOfWork>();
        _mockBlockRepository = new Mock<IBlockRepository>();
        _mockMapper = new Mock<IMapper>();
        _mockLogger = new Mock<ILogger<GetBlocksQueryHandler>>();

        _mockUnitOfWork.Setup(x => x.Blocks).Returns(_mockBlockRepository.Object);

        _handler = new GetBlocksQueryHandler(
            _mockUnitOfWork.Object,
            _mockMapper.Object,
            _mockLogger.Object);
    }

    [Fact]
    public async Task Handle_WithValidQuery_ShouldReturnPaginatedResult()
    {
        // Arrange
        var query = new GetBlocksQuery
        {
            PageNumber = 1,
            PageSize = 10,
            SearchTerm = null,
            BlockchainType = null
        };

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

        var paginatedResult = new PaginatedResult<BlockEntity>
        {
            TotalCount = 2,
            PageNumber = 1,
            PagesCount = 1,
            Result = blocks
        };

        var blockModels = new List<BlockModel>
        {
            new()
            {
                Id = blocks[0].Id,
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
                Id = blocks[1].Id,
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

        _mockBlockRepository
            .Setup(x => x.GetPaginatedAsync(1, 10, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(paginatedResult);

        _mockMapper
            .Setup(x => x.Map<IEnumerable<BlockModel>>(blocks))
            .Returns(blockModels);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.TotalCount.Should().Be(2);
        result.PageNumber.Should().Be(1);
        result.PagesCount.Should().Be(1);
        result.Result.Should().HaveCount(2);
        result.Result.First().Hash.Should().Be("block1");
        result.Result.Last().Hash.Should().Be("block2");
    }

    [Fact]
    public async Task Handle_WithSearchTerm_ShouldPassSearchTermToRepository()
    {
        // Arrange
        var query = new GetBlocksQuery
        {
            PageNumber = 1,
            PageSize = 10,
            SearchTerm = "block1",
            BlockchainType = null
        };

        var paginatedResult = new PaginatedResult<BlockEntity>
        {
            TotalCount = 1,
            PageNumber = 1,
            PagesCount = 1,
            Result = new List<BlockEntity>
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
                }
            }
        };

        var blockModels = new List<BlockModel>
        {
            new()
            {
                Id = paginatedResult.Result.First().Id,
                Hash = "block1",
                Height = 800000,
                BlockchainType = BlockchainType.Bitcoin,
                MerkleRoot = "merkle1",
                Timestamp = DateTime.UtcNow,
                Nonce = 12345,
                Size = 1000,
                TransactionCount = 5
            }
        };

        _mockBlockRepository
            .Setup(x => x.GetPaginatedAsync(1, 10, "block1", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(paginatedResult);

        _mockMapper
            .Setup(x => x.Map<IEnumerable<BlockModel>>(It.IsAny<IEnumerable<BlockEntity>>()))
            .Returns(blockModels);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.TotalCount.Should().Be(1);
        result.Result.Should().HaveCount(1);
        result.Result.First().Hash.Should().Be("block1");
    }

    [Fact]
    public async Task Handle_WhenRepositoryThrowsException_ShouldPropagateException()
    {
        // Arrange
        var query = new GetBlocksQuery
        {
            PageNumber = 1,
            PageSize = 10,
            SearchTerm = null,
            BlockchainType = null
        };

        _mockBlockRepository
            .Setup(x => x.GetPaginatedAsync(1, 10, null, null, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _handler.Handle(query, CancellationToken.None));
    }
}
