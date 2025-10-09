using BHS.Application.BlockCypher.Commands;
using BHS.Domain.Enums;
using BHS.WebAPI.Constants;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BHS.WebAPI.Endpoints;

internal static class HistoryEndpoints
{
    internal static RouteGroupBuilder MapHistoryEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/fetch-historical", async (
            [FromBody] FetchHistoricalBlocksRequest request,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var command = new FetchHistoricalBlocksCommand(
                request.BlockchainType,
                request.FromHeight,
                request.ToHeight,
                request.IncludeTransactions
            );

            var result = await mediator.Send(command, cancellationToken);
            return Results.Ok(result);
        })
        .WithName("FetchHistoricalBlocks")
        .WithSummary("Fetch historical blockchain data")
        .WithDescription("Fetches blocks and transactions for a specified height range");

        group.MapPost("/sync", async (
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var command = new SyncAllBlockchainsCommand();
            var result = await mediator.Send(command, cancellationToken);
            return Results.Ok(result);
        })
        .WithName("TriggerSync")
        .WithSummary("Trigger blockchain synchronization")
        .WithDescription("Manually triggers the blockchain synchronization process");

        group.MapPost("/sync-transactions", async (
            [FromBody] SyncTransactionsRequest request,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var command = new SyncTransactionsCommand(request.BlockchainType);
            var result = await mediator.Send(command, cancellationToken);
            return Results.Ok(result);
        })
        .WithName("SyncTransactions")
        .WithSummary("Sync transactions for existing blocks")
        .WithDescription("Syncs transactions for blocks that don't have transactions yet");

        return group;
    }
}

public record FetchHistoricalBlocksRequest
{
    public BlockchainType BlockchainType { get; init; }
    public int FromHeight { get; init; }
    public int ToHeight { get; init; }
    public bool IncludeTransactions { get; init; } = true;
}

public record SyncTransactionsRequest
{
    public BlockchainType BlockchainType { get; init; }
}