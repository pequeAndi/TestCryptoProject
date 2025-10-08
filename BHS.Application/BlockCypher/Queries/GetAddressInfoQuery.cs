using BHS.Application.DTOs.BlockCypher;
using MediatR;

namespace BHS.Application.BlockCypher.Queries;

public record GetAddressInfoQuery(string Address) : IRequest<BlockCypherAddressDto?>;
