using AutoMapper;
using BHS.Application.Blockchain.Models;
using BHS.Application.BlockCypher.Models;
using BHS.Application.Interfaces.Repositories;
using BHS.Application.Interfaces.Services;
using BHS.Domain.Entities;
using BHS.Domain.Entities.V2;
using BHS.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;

namespace BHS.Application.BlockCypher.Commands;

public class FetchBlockCommand : IRequest<Guid>
{
    public BlockchainType BlockchainType { get; set; }
    public int? Height { get; set; }
    public string? Hash { get; set; }
    public bool IncludeTransactions { get; set; } = true;
}

public class FetchBlockCommandHandler(
    IBlockCypherApiService apiService,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    ILogger<FetchBlockCommandHandler> logger)
    : IRequestHandler<FetchBlockCommand, Guid>
{
    public async Task<Guid> Handle(FetchBlockCommand request, CancellationToken cancellationToken)
    {
        try
        {
            logger.LogInformation("Fetching block for {BlockchainType} with Height: {Height}, Hash: {Hash}", 
                request.BlockchainType, request.Height, request.Hash);

            BlockModel? blockDto = null;
            
            if (request.Height.HasValue)
            {
                blockDto = await apiService.GetBlockByHeightAsync(request.BlockchainType, request.Height.Value);
            }
            else if (!string.IsNullOrEmpty(request.Hash))
            {
                blockDto = await apiService.GetBlockByHashAsync(request.BlockchainType, request.Hash);
            }

            if (blockDto == null)
            {
                throw new Exception($"Block not found for {request.BlockchainType}");
            }

            var existingBlock = await unitOfWork.Blocks.GetByHashAsync(blockDto.Hash, cancellationToken);
            if (existingBlock != null)
            {
                logger.LogInformation("Block {Hash} already exists in database", blockDto.Hash);
                return existingBlock.Id;
            }

            var block = mapper.Map<BlockEntity>(blockDto);
            block.BlockchainType = request.BlockchainType;

            await unitOfWork.Blocks.AddAsync(block,  cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Block {Hash} saved with ID: {BlockId}", block.Hash, block.Id);

            if (request.IncludeTransactions)
            {
                await FetchAndSaveTransactions(request.BlockchainType, block, cancellationToken);
            }

            return block.Id;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching and saving block for {BlockchainType}", request.BlockchainType);
            throw;
        }
    }

    private async Task FetchAndSaveTransactions(BlockchainType blockchainType, BlockEntity block, CancellationToken cancellationToken)
    {
        try
        {
            logger.LogInformation("Fetching transactions for block {Hash}", block.Hash);

            var transactionsDto = await apiService.GetBlockTransactionsAsync(blockchainType, block.Hash);

            if (transactionsDto.Length == 0)
            {
                logger.LogInformation("No transactions found for block {Hash}", block.Hash);
                return;
            }

            logger.LogInformation("Found {Count} transactions for block {Hash}", transactionsDto.Length, block.Hash);

            var savedTransactions = 0;
            var skippedTransactions = 0;

            foreach (var transactionDto in transactionsDto)
            {
                try
                {
                    var existingTransaction = await unitOfWork.Transactions.GetByHashAsync(transactionDto.Hash);
                    if (existingTransaction != null)
                    {
                        logger.LogDebug("Transaction {Hash} already exists, skipping", transactionDto.Hash);
                        skippedTransactions++;
                        continue;
                    }

                    var transaction = mapper.Map<TransactionEntity>(transactionDto);
                    transaction.BlockchainType = blockchainType;
                    transaction.BlockId = block.Id;

                    await unitOfWork.Transactions.AddAsync(transaction, cancellationToken);
                    await unitOfWork.SaveChangesAsync(cancellationToken);

                    if (transactionDto.Inputs?.Count > 0)
                    {
                        foreach (var inputDto in transactionDto.Inputs)
                        {
                            var input = mapper.Map<TransactionInputEntity>(inputDto);
                            input.TransactionId = transaction.Id;
                            await unitOfWork.TransactionInputs.AddAsync(input, cancellationToken);
                        }
                    }

                    if (transactionDto.Outputs?.Count > 0)
                    {
                        foreach (var outputDto in transactionDto.Outputs)
                        {
                            var output = mapper.Map<TransactionOutputEntity>(outputDto);
                            output.TransactionId = transaction.Id;
                            await unitOfWork.TransactionOutputs.AddAsync(output, cancellationToken);
                        }
                    }

                    await unitOfWork.SaveChangesAsync(cancellationToken);
                    savedTransactions++;
                    logger.LogDebug("Transaction {Hash} and its inputs/outputs saved", transaction.Hash);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Error saving transaction {Hash} for block {BlockHash}", 
                        transactionDto.Hash, block.Hash);
                    // Continue with next transaction instead of failing the entire block
                }
            }

            logger.LogInformation("Successfully saved {SavedCount} transactions for block {Hash} (skipped: {SkippedCount})", 
                savedTransactions, block.Hash, skippedTransactions);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching and saving transactions for block {Hash}", block.Hash);
            throw;
        }
    }
}
