using AutoMapper;
using BHS.Application.DTOs.BlockCypher;
using BHS.Application.DTOs.Response;
using BHS.Domain.Entities;

namespace BHS.Application.BlockCypher.Mappings;

public class BlockCypherMappingProfile : Profile
{
    public BlockCypherMappingProfile()
    {
        // Mapping from external API DTOs to Domain Entities
        CreateMap<BlockCypherAddressDto, AddressEntity>()
            .ForMember(dest => dest.TransactionCount, opt => opt.MapFrom(src => src.NTx))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => DateTime.UtcNow));

        // Mapping from Domain Entities to Response DTOs
        CreateMap<AddressEntity, BlockCypherAddressResponseDto>();

        // Legacy mappings for direct API responses (if needed)
        CreateMap<BlockCypherAddressDto, BlockCypherAddressResponseDto>()
            .ForMember(dest => dest.TransactionCount, opt => opt.MapFrom(src => src.NTx));

        CreateMap<BlockCypherBlockDto, BlockCypherBlockResponseDto>()
            .ForMember(dest => dest.TransactionCount, opt => opt.MapFrom(src => src.NTx));

        CreateMap<BlockCypherTransactionDto, BlockCypherTransactionResponseDto>();
    }
}
