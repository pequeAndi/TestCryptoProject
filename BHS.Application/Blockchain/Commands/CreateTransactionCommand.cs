using AutoMapper;
using BHS.Application.Blockchain.Models;
using BHS.Application.Common.Extensions;
using BHS.Application.Interfaces.Repositories;
using BHS.Application.Interfaces.Services;
using BHS.Domain.Entities;
using BHS.Domain.Entities.V2;
using MediatR;
using Microsoft.Extensions.Logging;

namespace BHS.Application.Blockchain.Commands;

public sealed class CreateTransactionCommand : IRequest<TransactionModel>
{
    public string BlockHash { get; set; } = string.Empty;
    public int BlockHeight { get; set; }
    public string Hash { get; set; } = string.Empty;
    public string[] Addresses { get; set; } = [];
    public decimal Total { get; set; }
    public decimal Fees { get; set; }
    public long Size { get; set; }
    public long VSize { get; set; }
    public string Preference { get; set; } = string.Empty;
    public string RelayedBy { get; set; } = string.Empty;
    public DateTime? Confirmed { get; set; }
    public DateTime? Received { get; set; }
    public int Version { get; set; }
    public long LockTime { get; set; }
    public bool DoubleSpend { get; set; }
    public int InputCount { get; set; }
    public int OutputCount { get; set; }
    public int Confirmations { get; set; }
    public double Confidence { get; set; }
    public int ReceiveCount { get; set; }
    public string ChangeAddress { get; set; } = string.Empty;
    public int BlockIndex { get; set; }
    public bool OptInRbf { get; set; }
    public string DoubleOf { get; set; } = string.Empty;
    public string DataProtocol { get; set; } = string.Empty;
    public string Hex { get; set; } = string.Empty;
    public string NextInputs { get; set; } = string.Empty;
    public string NextOutputs { get; set; } = string.Empty;
    public string Chain { get; set; } = string.Empty;
    public TransactionInputModel[] Inputs { get; set; } = [];
    public TransactionOutputModel[] Outputs { get; set; } = [];
}

public sealed class CreateTransactionCommandHandler(IMapper mapper, ILogger<CreateTransactionCommandHandler> logger, IUnitOfWork unitOfWork, IBlockCypherApiService blockCypherApiService) : IRequestHandler<CreateTransactionCommand, TransactionModel>
{
    public async Task<TransactionModel> Handle(CreateTransactionCommand request, CancellationToken cancellationToken)
    {
        try
        {
            await unitOfWork.BeginTransactionAsync(cancellationToken);
            var blockchainType = request.Chain.GetTypeByChain();
            
            var existingTransaction = await unitOfWork.Transactions.GetByHashAsync(request.Hash);
            if (existingTransaction != null)
            {
                logger.LogInformation("Transaction with hash {Hash} already exists", request.Hash);
                await unitOfWork.CommitAsync(cancellationToken);
                return mapper.Map<TransactionModel>(existingTransaction);
            }
            
            var block = await unitOfWork.Blocks.GetByHashAsync(request.BlockHash, cancellationToken);
            if (block == null)
            {
                if (string.IsNullOrEmpty(request.BlockHash))
                {
                    logger.LogWarning("Block hash is empty for transaction {TransactionHash}", request.Hash);
                    await unitOfWork.RollbackAsync(cancellationToken);
                    throw new InvalidOperationException("Block hash is required but was empty");
                }
                
                logger.LogInformation("Block with hash {BlockHash} not found in DB, fetching from API for transaction {TransactionHash}", 
                    request.BlockHash, request.Hash);
                
                var blockModel = await blockCypherApiService.GetBlockByHashAsync(blockchainType, request.BlockHash);
                if (blockModel == null)
                {
                    logger.LogWarning("Block with hash {BlockHash} not found in API for transaction {TransactionHash}", 
                        request.BlockHash, request.Hash);
                    await unitOfWork.RollbackAsync(cancellationToken);
                    throw new InvalidOperationException($"Block with hash {request.BlockHash} not found in API");
                }
                block = mapper.Map<BlockEntity>(blockModel);
                block.Id = Guid.NewGuid();
                await unitOfWork.Blocks.AddAsync(block, cancellationToken);
                
                logger.LogInformation("Successfully fetched block {BlockHash} with ID {BlockId} for transaction {TransactionHash}", 
                    request.BlockHash, block.Id, request.Hash);
            }

            var transaction = new TransactionEntity
            {
                Id = Guid.NewGuid(),
                BlockId = block.Id,
                CreatedAt = DateTime.UtcNow,
                BlockchainType = blockchainType,
                Hash = request.Hash,
                Timestamp = request.Confirmed ?? request.Received ?? DateTime.UtcNow,
                TotalInput = request.Total,
                TotalOutput = request.Total,
                Fee = request.Fees,
                InputCount = request.InputCount,
                OutputCount = request.OutputCount,
                Size = request.Size,
                Version = request.Version,
                LockTime = request.LockTime.ToString(),
                Confirmed = request.Confirmed.HasValue,
                Confirmations = request.Confirmations,
                Confidence = (decimal)request.Confidence,
                ReceiveCount = request.ReceiveCount.ToString(),
                ChangeAddress = request.ChangeAddress,
                BlockIndex = request.BlockIndex,
                OptInRbf = request.OptInRbf,
                DoubleOf = request.DoubleOf,
                DataProtocol = request.DataProtocol,
                Hex = request.Hex,
                NextInputs = request.NextInputs,
                NextOutputs = request.NextOutputs,
                Block = block,
                Inputs = [],
                Outputs = []
            };
            
            await unitOfWork.Transactions.AddAsync(transaction, cancellationToken);
            
            foreach (var inputModel in request.Inputs)
            {
                var inputEntity = mapper.Map<TransactionInputEntity>(inputModel);
                inputEntity.TransactionId = transaction.Id;
                inputEntity.Transaction = transaction;
                
                await unitOfWork.TransactionInputs.AddAsync(inputEntity, cancellationToken);
                transaction.Inputs.Add(inputEntity);
            }
            
            foreach (var outputModel in request.Outputs)
            {
                var outputEntity = mapper.Map<TransactionOutputEntity>(outputModel);
                outputEntity.TransactionId = transaction.Id;
                outputEntity.Transaction = transaction;
                
                await unitOfWork.TransactionOutputs.AddAsync(outputEntity, cancellationToken);
                transaction.Outputs.Add(outputEntity);
            }
            
            logger.LogInformation("Saving transaction {TransactionHash} with BlockId {BlockId}", 
                transaction.Hash, transaction.BlockId);
            
            await unitOfWork.SaveChangesAsync(cancellationToken);
            await unitOfWork.CommitAsync(cancellationToken);
            
            logger.LogInformation("Successfully created transaction {Hash} for {BlockchainType}", 
                transaction.Hash, blockchainType);
            
            return mapper.Map<TransactionModel>(transaction);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to create transaction {Hash} for {BlockchainType}", 
                request.Hash, request.Chain);
            await unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }
}