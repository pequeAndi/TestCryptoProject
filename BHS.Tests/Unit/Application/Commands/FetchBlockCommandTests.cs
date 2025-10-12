using AutoMapper;
using BHS.Application.BlockCypher.Commands;
using BHS.Application.Blockchain.Models;
using BHS.Application.BlockCypher.Models;
using BHS.Application.Interfaces.Repositories;
using BHS.Application.Interfaces.Services;
using BHS.Domain.Entities;
using BHS.Domain.Entities.V2;
using BHS.Domain.Enums;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace BHS.Tests.Unit.Application.Commands;

public class FetchBlockCommandTests
{
    private readonly Mock<IBlockCypherApiService> _mockApiService;
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly Mock<IBlockRepository> _mockBlockRepository;
    private readonly Mock<IMapper> _mockMapper;
    private readonly Mock<ILogger<FetchBlockCommandHandler>> _mockLogger;
    private readonly FetchBlockCommandHandler _handler;

    public FetchBlockCommandTests()
    {
        _mockApiService = new Mock<IBlockCypherApiService>();
        _mockUnitOfWork = new Mock<IUnitOfWork>();
        _mockBlockRepository = new Mock<IBlockRepository>();
        _mockMapper = new Mock<IMapper>();
        _mockLogger = new Mock<ILogger<FetchBlockCommandHandler>>();

        _mockUnitOfWork.Setup(x => x.Blocks).Returns(_mockBlockRepository.Object);

        _handler = new FetchBlockCommandHandler(
            _mockApiService.Object,
            _mockUnitOfWork.Object,
            _mockMapper.Object,
            _mockLogger.Object);
    }

    [Fact]
    public async Task Handle_WhenBlockExists_ShouldReturnExistingBlockId()
    {
        // Arrange
        var command = new FetchBlockCommand
        {
            BlockchainType = BlockchainType.Bitcoin,
            Height = 800000,
            IncludeTransactions = false
        };

        var existingBlock = new BlockEntity
        {
            Id = Guid.NewGuid(),
            Hash = "test-hash",
            Height = 800000,
            BlockchainType = BlockchainType.Bitcoin
        };

        var blockModel = new BlockModel
        {
            Hash = "test-hash",
            Height = 800000
        };

        _mockApiService
            .Setup(x => x.GetBlockByHeightAsync(BlockchainType.Bitcoin, 800000))
            .ReturnsAsync(blockModel);

        _mockBlockRepository
            .Setup(x => x.GetByHashAsync("test-hash", It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingBlock);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().Be(existingBlock.Id);
        _mockUnitOfWork.Verify(x => x.Blocks.AddAsync(It.IsAny<BlockEntity>(), It.IsAny<CancellationToken>()), Times.Never);
        _mockUnitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenBlockDoesNotExist_ShouldCreateNewBlock()
    {
        // Arrange
        var command = new FetchBlockCommand
        {
            BlockchainType = BlockchainType.Bitcoin,
            Height = 800000,
            IncludeTransactions = false
        };

        var blockModel = new BlockModel
        {
            Hash = "new-block-hash",
            Height = 800000,
            MerkleRoot = "merkle-root",
            Timestamp = DateTime.UtcNow,
            Nonce = 12345,
            Size = 1000,
            TransactionCount = 0
        };

        var blockEntity = new BlockEntity
        {
            Id = Guid.NewGuid(),
            Hash = "new-block-hash",
            Height = 800000,
            BlockchainType = BlockchainType.Bitcoin,
            MerkleRoot = "merkle-root",
            Timestamp = DateTime.UtcNow,
            Nonce = 12345,
            Size = 1000,
            TransactionCount = 0
        };

        _mockApiService
            .Setup(x => x.GetBlockByHeightAsync(BlockchainType.Bitcoin, 800000))
            .ReturnsAsync(blockModel);

        _mockBlockRepository
            .Setup(x => x.GetByHashAsync("new-block-hash", It.IsAny<CancellationToken>()))
            .ReturnsAsync((BlockEntity?)null);

        _mockMapper
            .Setup(x => x.Map<BlockEntity>(blockModel))
            .Returns(blockEntity);

        _mockBlockRepository
            .Setup(x => x.AddAsync(It.IsAny<BlockEntity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(blockEntity);

        _mockUnitOfWork
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeEmpty();
        _mockBlockRepository.Verify(x => x.AddAsync(It.Is<BlockEntity>(b => 
            b.Hash == "new-block-hash" && 
            b.Height == 800000 && 
            b.BlockchainType == BlockchainType.Bitcoin), It.IsAny<CancellationToken>()), Times.Once);
        _mockUnitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenApiServiceThrowsException_ShouldPropagateException()
    {
        // Arrange
        var command = new FetchBlockCommand
        {
            BlockchainType = BlockchainType.Bitcoin,
            Height = 800000,
            IncludeTransactions = false
        };

        _mockApiService
            .Setup(x => x.GetBlockByHeightAsync(BlockchainType.Bitcoin, 800000))
            .ThrowsAsync(new Exception("API Error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WhenBlockNotFound_ShouldThrowException()
    {
        // Arrange
        var command = new FetchBlockCommand
        {
            BlockchainType = BlockchainType.Bitcoin,
            Height = 800000,
            IncludeTransactions = false
        };

        _mockApiService
            .Setup(x => x.GetBlockByHeightAsync(BlockchainType.Bitcoin, 800000))
            .ReturnsAsync((BlockModel?)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(() => _handler.Handle(command, CancellationToken.None));
        exception.Message.Should().Contain("Block not found for Bitcoin");
    }
}
