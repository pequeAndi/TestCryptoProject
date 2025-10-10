using AutoMapper;
using BHS.Application.Blockchain.Models;
using BHS.Application.Interfaces.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;
using BHS.Domain.Enums;

namespace BHS.Application.Blockchain.Queries;

public sealed class GetAllTransactionsQuery : IRequest<IEnumerable<TransactionModel>>
{
    public string? SearchTerm { get; set; }
    public string? BlockchainType { get; set; }
}

public sealed class GetAllTransactionsQueryHandler(ITransactionRepository transactionRepository, IMapper mapper, ILogger<GetAllTransactionsQueryHandler> logger)
    : IRequestHandler<GetAllTransactionsQuery, IEnumerable<TransactionModel>>
{
    public async Task<IEnumerable<TransactionModel>> Handle(GetAllTransactionsQuery request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Getting all transactions - SearchTerm: {SearchTerm}, BlockchainType: {BlockchainType}", 
            request.SearchTerm, request.BlockchainType);

        var transactions = await transactionRepository.GetAllAsync(
            request.SearchTerm,
            request.BlockchainType,
            cancellationToken);

        return mapper.Map<IEnumerable<TransactionModel>>(transactions);
    }
}
