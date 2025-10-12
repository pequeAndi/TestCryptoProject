using AutoMapper;
using BHS.Application.Interfaces.Repositories;
using BHS.Application.Interfaces.Services;
using BHS.Domain.Entities;
using BHS.Domain.Entities.V2;
using BHS.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;

namespace BHS.Application.Blockchain.Commands;

public class PollForBlockCommand : IRequest<Guid>
{
    public BlockchainType BlockchainType { get; set; }
    public int Height { get; set; }
    public bool IncludeTransactions { get; set; } = true;
    public int MaxAttempts { get; set; } = 10;
    public int DelayMilliseconds { get; set; } = 2000;
}

public class PollForBlockCommandHandler(
    IBlockCypherApiService apiService,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    ILogger<PollForBlockCommandHandler> logger)
    : IRequestHandler<PollForBlockCommand, Guid>
{
    public async Task<Guid> Handle(PollForBlockCommand request, CancellationToken cancellationToken)
    {
        try
        {
            logger.LogInformation("Polling for block {Height} on {BlockchainType} with max {MaxAttempts} attempts", 
                request.Height, request.BlockchainType, request.MaxAttempts);

            // Check if block already exists
            var existingBlock = await unitOfWork.Blocks.GetByHeightAsync(request.BlockchainType, request.Height, cancellationToken);
            if (existingBlock != null)
            {
                logger.LogInformation("Block {Height} already exists in database", request.Height);
                return existingBlock.Id;
            }

            // Poll for the block using the new polling method
            var blockModel = await apiService.PollForBlockByHeightAsync(
                request.BlockchainType, 
                request.Height, 
                request.MaxAttempts, 
                request.DelayMilliseconds);

            if (blockModel == null)
            {
                throw new Exception($"Block {request.Height} not found for {request.BlockchainType} after {request.MaxAttempts} attempts");
            }

            // Check again if block was added during polling
            var existingBlockAfterPoll = await unitOfWork.Blocks.GetByHashAsync(blockModel.Hash, cancellationToken);
            if (existingBlockAfterPoll != null)
            {
                logger.LogInformation("Block {Hash} already exists in database after polling", blockModel.Hash);
                return existingBlockAfterPoll.Id;
            }

            var block = mapper.Map<BlockEntity>(blockModel);
            block.BlockchainType = request.BlockchainType;

            await unitOfWork.Blocks.AddAsync(block, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Block {Hash} saved with ID: {BlockId} after polling", block.Hash, block.Id);

            if (request.IncludeTransactions)
            {
                await FetchAndSaveTransactions(request.BlockchainType, block, cancellationToken);
            }

            return block.Id;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error polling and saving block {Height} for {BlockchainType}", 
                request.Height, request.BlockchainType);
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
