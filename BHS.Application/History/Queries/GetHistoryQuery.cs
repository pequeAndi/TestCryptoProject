using AutoMapper;
using BHS.Application.History.Models;
using BHS.Application.Interfaces.Repositories;
using BHS.Domain.Entities;
using BHS.Domain.Enums;
using FluentValidation;
using MediatR;

namespace BHS.Application.History.Queries;

public sealed class GetHistoryQuery : IRequest<PaginatedResultModel<BlockchainModel>>
{
    public BlockchainType? Type { get; init; }
    public DateTime? CreatedFrom { get; init; }
    public DateTime? CreatedTo { get; init; }
    
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
}

public sealed class GetHistoryQueryValidator : AbstractValidator<GetHistoryQuery>
{
    public GetHistoryQueryValidator()
    {
        RuleFor(x => x.Type)
            .IsInEnum()
            .When(x => x.Type != null) ;
        
        RuleFor(x => x.CreatedFrom)
            .LessThanOrEqualTo(x => x.CreatedTo ?? DateTime.MaxValue)
            .When(x => x.CreatedFrom != null);

        RuleFor(x => x.CreatedTo)
            .GreaterThanOrEqualTo(x => x.CreatedFrom ?? DateTime.MinValue)
            .When(x => x.CreatedTo != null);
        
        RuleFor(x => x.PageNumber).GreaterThan(0).WithMessage("Page number must be greater than zero");
        RuleFor(x => x.PageSize).GreaterThan(0).WithMessage("Page size must be greater than zero");
    }
}

public sealed class GetHistoryQueryHandler(IBlockchainRepository repository, IMapper mapper) 
    : IRequestHandler<GetHistoryQuery, PaginatedResultModel<BlockchainModel>>
{
    public async Task<PaginatedResultModel<BlockchainModel>> Handle(GetHistoryQuery request, CancellationToken ct)
    {
        var result = await repository.GetWithPagination(mapper.Map<HistoryFilter>(request), ct);
        return mapper.Map<PaginatedResultModel<BlockchainModel>>(result);
    }
}

