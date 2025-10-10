using AutoMapper;
using BHS.Application.Blockchain.Models;
using BHS.Application.Common.Extensions;
using BHS.Application.Interfaces.Repositories;
using BHS.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace BHS.Application.Blockchain.Commands;

public sealed class CreateBlockCommand : IRequest<BlockModel>
{
    public string Hash { get; set; } = string.Empty;
    public int Height { get; set; }
    public string Chain { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public decimal Fees { get; set; }
    public long Size { get; set; }
    public long VSize { get; set; }
    public long Version { get; set; }
    public DateTime Time { get; set; }
    public DateTime ReceivedTime { get; set; }
    public string CoinbaseAddress { get; set; } = string.Empty;
    public string RelayedBy { get; set; } = string.Empty;
    public long Bits { get; set; }
    public long Nonce { get; set; }
    public int TransactionCount { get; set; }
    public string PreviousBlock { get; set; } = string.Empty;
    public string MerkleRoot { get; set; } = string.Empty;
    public string[] TransactionIds { get; set; } = [];
    public int Depth { get; set; }
    public string PreviousBlockUrl { get; set; } = string.Empty;
    public string TransactionUrl { get; set; } = string.Empty;
    public string NextTransactionIds { get; set; } = string.Empty;
}

public sealed class CreateBlockCommandHandler(IMapper mapper, ILogger<CreateBlockCommandHandler> logger, IUnitOfWork unitOfWork) : IRequestHandler<CreateBlockCommand, BlockModel>
{
    public async Task<BlockModel> Handle(CreateBlockCommand request, CancellationToken cancellationToken)
    {
        try
        {
            await unitOfWork.BeginTransactionAsync(cancellationToken);
            var blockchainType = request.Chain.GetTypeByChain();
            
            var existingBlock = await unitOfWork.Blocks.GetByHashAsync(request.Hash, cancellationToken);
            if (existingBlock != null)
            {
                logger.LogInformation("Block with hash {Hash} already exists", request.Hash);
                await unitOfWork.CommitAsync(cancellationToken);
                return mapper.Map<BlockModel>(existingBlock);
            }

            var block = new BlockEntity
            {
                Id = Guid.NewGuid(),
                BlockchainType = blockchainType,
                Hash = request.Hash,
                Height = request.Height,
                PreviousBlockHash = request.PreviousBlock,
                Timestamp = request.Time,
                MerkleRoot = request.MerkleRoot,
                Nonce = request.Nonce,
                TransactionCount = request.TransactionCount,
                Size = request.Size,
                Version = request.Version,
                Bits = request.Bits.ToString(),
                TotalFees = request.Fees,
                Transactions = [],
            };
            
            if (!string.IsNullOrEmpty(request.PreviousBlock))
            {
                var previousBlock = await unitOfWork.Blocks.GetByHashAsync(request.PreviousBlock, cancellationToken);
                if (previousBlock != null)
                {
                    block.PreviousBlock = previousBlock;
                }
            }
            
            await unitOfWork.Blocks.AddAsync(block, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            await unitOfWork.CommitAsync(cancellationToken);
            
            logger.LogInformation("Successfully created block {Hash} (Height: {Height}) for {BlockchainType}", 
                block.Hash, block.Height, blockchainType);
            
            return mapper.Map<BlockModel>(block);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to create block {Hash} (Height: {Height}) for {BlockchainType}", 
                request.Hash, request.Height, request.Chain);
            await unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }
}