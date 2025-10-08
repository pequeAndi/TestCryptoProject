using AutoMapper;
using BHS.Application.History.Queries;
using BHS.WebAPI.Constants;
using BHS.WebAPI.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BHS.WebAPI.Endpoints;

internal static class HistoryEndpoints
{
    internal static RouteGroupBuilder MapHistoryEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet(EndpointConstants.Slash, async (
            IMediator mediatr, 
            IMapper mapper, 
            CancellationToken ct,
            [FromQuery] BHS.Domain.Enums.BlockchainType? type = null,
            [FromQuery] DateTime? createdFrom = null,
            [FromQuery] DateTime? createdTo = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10) =>
        {
            var dto = new HistoryFilterDto
            {
                Type = type,
                CreatedFrom = createdFrom,
                CreatedTo = createdTo,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
            
            return mapper.Map<ResultWithPaginationDto<BlockchainDto>>(
                await mediatr.Send(mapper.Map<GetHistoryQuery>(dto), ct));
        });

        return group;
    }
}