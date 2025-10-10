using AutoMapper;
using BHS.Application.Blockchain.Models;
using BHS.Application.Interfaces.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;
using BHS.Domain.Enums;

namespace BHS.Application.Blockchain.Queries;

public sealed class GetAllBlocksQuery : IRequest<IEnumerable<BlockModel>>
{
    public string? SearchTerm { get; set; }
    public string? BlockchainType { get; set; }
}

public sealed class GetAllBlocksQueryHandler(IBlockRepository blockRepository, IMapper mapper, ILogger<GetAllBlocksQueryHandler> logger)
    : IRequestHandler<GetAllBlocksQuery, IEnumerable<BlockModel>>
{
    public async Task<IEnumerable<BlockModel>> Handle(GetAllBlocksQuery request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Getting all blocks - SearchTerm: {SearchTerm}, BlockchainType: {BlockchainType}", 
            request.SearchTerm, request.BlockchainType);

        var blocks = await blockRepository.GetAllAsync(
            request.SearchTerm,
            request.BlockchainType,
            cancellationToken);

        return mapper.Map<IEnumerable<BlockModel>>(blocks);
    }
}
