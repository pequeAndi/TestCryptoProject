using AutoMapper;
using BHS.Application.Blockchain.Models;
using BHS.Application.Blockchain.Queries;
using BHS.Application.History.Models;
using BHS.WebAPI.Dtos;
using BHS.WebAPI.Dtos.WebHooks;

namespace BHS.WebAPI.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<ExternalTransactionInputDto, TransactionInputModel>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.TransactionId, opt => opt.Ignore())
            .ForMember(dest => dest.Transaction, opt => opt.Ignore())
            .ForMember(dest => dest.PreviousOutputTxHash, opt => opt.MapFrom(src => src.PreviousHash))
            .ForMember(dest => dest.PreviousOutputIndex, opt => opt.MapFrom(src => src.OutputIndex))
            .ForMember(dest => dest.ScriptSig, opt => opt.MapFrom(src => src.Script))
            .ForMember(dest => dest.ScriptSigAsm, opt => opt.MapFrom(src => src.ScriptType))
            .ForMember(dest => dest.Sequence, opt => opt.MapFrom(src => src.Sequence))
            .ForMember(dest => dest.Addresses, opt => opt.MapFrom(src => string.Join(",", src.Addresses)))
            .ForMember(dest => dest.ScriptType, opt => opt.MapFrom(src => src.ScriptType))
            .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.OutputValue))
            .ForMember(dest => dest.Age, opt => opt.MapFrom(src => src.Age))
            .ForMember(dest => dest.WalletName, opt => opt.MapFrom(src => src.WalletName))
            .ForMember(dest => dest.WalletToken, opt => opt.MapFrom(src => src.WalletToken));

        CreateMap<ExternalTransactionOutputDto, TransactionOutputModel>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.TransactionId, opt => opt.Ignore())
            .ForMember(dest => dest.Transaction, opt => opt.Ignore())
            .ForMember(dest => dest.Index, opt => opt.Ignore())
            .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Value))
            .ForMember(dest => dest.ScriptPubKey, opt => opt.MapFrom(src => src.Script))
            .ForMember(dest => dest.ScriptPubKeyAsm, opt => opt.MapFrom(src => src.ScriptType))
            .ForMember(dest => dest.ScriptPubKeyType, opt => opt.MapFrom(src => src.ScriptType))
            .ForMember(dest => dest.Addresses, opt => opt.MapFrom(src => src.Addresses))
            .ForMember(dest => dest.SpentBy, opt => opt.MapFrom(src => src.SpentBy))
            .ForMember(dest => dest.DataHex, opt => opt.MapFrom(src => src.DataHex))
            .ForMember(dest => dest.DataString, opt => opt.MapFrom(src => src.DataString))
            .ForMember(dest => dest.Spent, opt => opt.Ignore())
            .ForMember(dest => dest.SpentHeight, opt => opt.Ignore())
            .ForMember(dest => dest.SpentTime, opt => opt.Ignore());

        CreateMap<BlockModel, BlockDto>();
        CreateMap<TransactionModel, TransactionDto>();
        CreateMap<PaginatedResultModel<BlockModel>, GetBlocksResponseDto>();
        CreateMap<GetBlocksRequestDto, GetBlocksQuery>();
        CreateMap<GetAllBlocksRequestDto, GetAllBlocksQuery>();
        CreateMap<GetAllTransactionsRequestDto, GetAllTransactionsQuery>();
    }
}