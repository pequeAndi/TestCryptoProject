using BHS.Application.DTOs.BlockCypher;
using BHS.Application.Interfaces.Services;
using MediatR;

namespace BHS.Application.BlockCypher.Queries;

public class GetAddressInfoQueryHandler : IRequestHandler<GetAddressInfoQuery, BlockCypherAddressDto?>
{
    private readonly IBlockCypherService _blockCypherService;

    public GetAddressInfoQueryHandler(IBlockCypherService blockCypherService)
    {
        _blockCypherService = blockCypherService;
    }

    public async Task<BlockCypherAddressDto?> Handle(GetAddressInfoQuery request, CancellationToken cancellationToken)
    {
        return await _blockCypherService.GetAddressInfoAsync(request.Address, cancellationToken);
    }
}
