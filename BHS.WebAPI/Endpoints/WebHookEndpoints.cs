using AutoMapper;
using BHS.Application.Blockchain.Commands;
using BHS.Application.Blockchain.Models;
using BHS.Application.Common.Extensions;
using BHS.Domain.Enums;
using BHS.WebAPI.Constants;
using BHS.WebAPI.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BHS.WebAPI.Endpoints;

internal static class WebHookEndpoints
{
    internal static WebApplication MapWebHookEndpoints(this WebApplication app)
    {
        app.MapPost(EndpointConstants.BlockWebHook, async ([FromRoute] string blockchainType, [FromBody] ExternalBlockDto externalBlockDto, IMediator mediator) =>
            {
                if (!Enum.TryParse<BlockchainType>(blockchainType, true, out var parsedBlockchainType))
                {
                    return Results.BadRequest($"Invalid blockchain type: {blockchainType}");
                }

                var command = new CreateBlockCommand
                {
                    Hash = externalBlockDto.Hash,
                    Height = externalBlockDto.Height,
                    Chain = externalBlockDto.Chain,
                    Total = externalBlockDto.Total,
                    Fees = externalBlockDto.Fees,
                    Size = externalBlockDto.Size,
                    VSize = externalBlockDto.VSize,
                    Version = externalBlockDto.Version,
                    Time = externalBlockDto.Time,
                    ReceivedTime = externalBlockDto.ReceivedTime,
                    CoinbaseAddress = externalBlockDto.CoinbaseAddress,
                    RelayedBy = externalBlockDto.RelayedBy,
                    Bits = externalBlockDto.Bits,
                    Nonce = externalBlockDto.Nonce,
                    TransactionCount = externalBlockDto.TransactionCount,
                    PreviousBlock = externalBlockDto.PreviousBlock,
                    MerkleRoot = externalBlockDto.MerkleRoot,
                    TransactionIds = externalBlockDto.TransactionIds,
                    Depth = externalBlockDto.Depth,
                    PreviousBlockUrl = externalBlockDto.PreviousBlockUrl,
                    TransactionUrl = externalBlockDto.TransactionUrl,
                    NextTransactionIds = externalBlockDto.NextTransactionIds
                };

                return Results.Ok(await mediator.Send(command)); //Add here mapping to return DTO from db
            })
            .WithDescription("Create a new block from webhook");

        app.MapPost(EndpointConstants.TransactionWebHook, async ([FromRoute] string blockchainType, [FromBody] ExternalTransactionDto externalTransactionDto, IMediator mediator, IMapper mapper) =>
            {
                if (!Enum.TryParse<BlockchainType>(blockchainType, true, out var parsedBlockchainType))
                {
                    return Results.BadRequest($"Invalid blockchain type: {blockchainType}");
                }

                var command = new CreateTransactionCommand
                {
                    BlockHash = externalTransactionDto.BlockHash,
                    BlockHeight = externalTransactionDto.BlockHeight,
                    Hash = externalTransactionDto.Hash,
                    Addresses = externalTransactionDto.Addresses,
                    Total = externalTransactionDto.Total,
                    Fees = externalTransactionDto.Fees,
                    Size = externalTransactionDto.Size,
                    VSize = externalTransactionDto.VSize,
                    Preference = externalTransactionDto.Preference,
                    RelayedBy = externalTransactionDto.RelayedBy,
                    Confirmed = externalTransactionDto.Confirmed,
                    Received = externalTransactionDto.Received,
                    Version = externalTransactionDto.Version,
                    LockTime = externalTransactionDto.LockTime,
                    DoubleSpend = externalTransactionDto.DoubleSpend,
                    InputCount = externalTransactionDto.InputCount,
                    OutputCount = externalTransactionDto.OutputCount,
                    Confirmations = externalTransactionDto.Confirmations,
                    Confidence = externalTransactionDto.Confidence,
                    ReceiveCount = externalTransactionDto.ReceiveCount,
                    ChangeAddress = externalTransactionDto.ChangeAddress,
                    BlockIndex = externalTransactionDto.BlockIndex,
                    OptInRbf = externalTransactionDto.OptInRbf,
                    DoubleOf = externalTransactionDto.DoubleOf,
                    DataProtocol = externalTransactionDto.DataProtocol,
                    Hex = externalTransactionDto.Hex,
                    NextInputs = externalTransactionDto.NextInputs,
                    NextOutputs = externalTransactionDto.NextOutputs,
                    Chain = parsedBlockchainType.ToBlockCypherFormat(),
                    Inputs = mapper.Map<TransactionInputModel[]>(externalTransactionDto.Inputs),
                    Outputs = mapper.Map<TransactionOutputModel[]>(externalTransactionDto.Outputs)
                };

                var result = await mediator.Send(command);
                return Results.Ok(result);
            })
            .WithDescription("Create a new transaction from webhook");

        return app;
    }
}