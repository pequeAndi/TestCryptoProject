using AutoMapper;
using BHS.Application.Blockchain.Models;
using BHS.Application.History.Models;
using BHS.Application.Interfaces.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace BHS.Application.Blockchain.Queries;

public sealed class GetBlocksQuery : IRequest<PaginatedResultModel<BlockModel>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SearchTerm { get; set; }
    public string? BlockchainType { get; set; }
}

public sealed class GetBlocksQueryHandler : IRequestHandler<GetBlocksQuery, PaginatedResultModel<BlockModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<GetBlocksQueryHandler> _logger;

    public GetBlocksQueryHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<GetBlocksQueryHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PaginatedResultModel<BlockModel>> Handle(GetBlocksQuery request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Getting blocks with pagination - Page: {PageNumber}, Size: {PageSize}", 
                request.PageNumber, request.PageSize);

            var result = await _unitOfWork.Blocks.GetPaginatedAsync(
                request.PageNumber,
                request.PageSize,
                request.SearchTerm,
                request.BlockchainType,
                cancellationToken);

            var blockModels = _mapper.Map<IEnumerable<BlockModel>>(result.Result);

            return new PaginatedResultModel<BlockModel>
            {
                TotalCount = result.TotalCount,
                PageNumber = result.PageNumber,
                PagesCount = result.PagesCount,
                Result = blockModels
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get blocks with pagination");
            throw;
        }
    }
}
