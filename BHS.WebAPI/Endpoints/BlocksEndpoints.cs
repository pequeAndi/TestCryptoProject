using AutoMapper;
using BHS.Application.Blockchain.Queries;
using BHS.WebAPI.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BHS.WebAPI.Endpoints;

public static class BlocksEndpoints
{
    public static void MapBlocksEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/blocks")
            .WithTags("Blocks")
            .WithOpenApi();

        group.MapGet("/", GetBlocks)
            .WithName("GetBlocks")
            .WithSummary("Get blocks with pagination")
            .WithDescription("Retrieves blocks with pagination, filtering, and search capabilities")
            .Produces<GetBlocksResponseDto>(200)
            .Produces(400)
            .Produces(500);

        group.MapGet("/all", GetAllBlocks)
            .WithName("GetAllBlocks")
            .WithSummary("Get all blocks without pagination")
            .WithDescription("Retrieves all blocks with filtering and search capabilities")
            .Produces<IEnumerable<BlockDto>>(200)
            .Produces(400)
            .Produces(500);
    }

    private static async Task<IResult> GetBlocks(
        [AsParameters] GetBlocksRequestDto request,
        IMediator mediator,
        IMapper mapper,
        CancellationToken cancellationToken)
    {
        try
        {
            var query = mapper.Map<GetBlocksQuery>(request);
            var result = await mediator.Send(query, cancellationToken);
            var response = mapper.Map<GetBlocksResponseDto>(result);
            
            return Results.Ok(response);
        }
        catch (Exception ex)
        {
            return Results.Problem(
                detail: ex.Message,
                statusCode: 500,
                title: "Internal Server Error");
        }
    }

    private static async Task<IResult> GetAllBlocks(
        [AsParameters] GetAllBlocksRequestDto request,
        IMediator mediator,
        IMapper mapper,
        CancellationToken cancellationToken)
    {
        try
        {
            var query = mapper.Map<GetAllBlocksQuery>(request);
            var result = await mediator.Send(query, cancellationToken);
            var response = mapper.Map<IEnumerable<BlockDto>>(result);
            
            return Results.Ok(response);
        }
        catch (Exception ex)
        {
            return Results.Problem(
                detail: ex.Message,
                statusCode: 500,
                title: "Internal Server Error");
        }
    }
}
