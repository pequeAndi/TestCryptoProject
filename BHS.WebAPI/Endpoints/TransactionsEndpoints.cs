using AutoMapper;
using BHS.Application.Blockchain.Queries;
using BHS.WebAPI.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BHS.WebAPI.Endpoints;

public static class TransactionsEndpoints
{
    public static void MapTransactionsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/transactions")
            .WithTags("Transactions")
            .WithOpenApi();

        group.MapGet("/all", GetAllTransactions)
            .WithName("GetAllTransactions")
            .WithSummary("Get all transactions without pagination")
            .WithDescription("Retrieves all transactions with filtering and search capabilities")
            .Produces<IEnumerable<TransactionDto>>(200)
            .Produces(400)
            .Produces(500);
    }

    private static async Task<IResult> GetAllTransactions(
        [AsParameters] GetAllTransactionsRequestDto request,
        IMediator mediator,
        IMapper mapper,
        CancellationToken cancellationToken)
    {
        try
        {
            var query = mapper.Map<GetAllTransactionsQuery>(request);
            var result = await mediator.Send(query, cancellationToken);
            var response = mapper.Map<IEnumerable<TransactionDto>>(result);
            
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
