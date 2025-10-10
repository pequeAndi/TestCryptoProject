using AutoMapper;
using BHS.Application.Blockchain.Models;
using BHS.Domain.Entities;
using BHS.Domain.Entities.V2;

namespace BHS.Application.Blockchain.Models;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
              CreateMap<BlockEntity, BlockModel>()
            .ForMember(dest => dest.BlockchainType, opt => opt.MapFrom(src => src.BlockchainType))
            .ForMember(dest => dest.PreviousBlock, opt => opt.Ignore())
            .ForMember(dest => dest.NextBlocks, opt => opt.Ignore())
            .ForMember(dest => dest.Hash, opt => opt.MapFrom(src => src.Hash))
            .ForMember(dest => dest.Height, opt => opt.MapFrom(src => src.Height))
            .ForMember(dest => dest.PreviousBlockHash, opt => opt.MapFrom(src => src.PreviousBlockHash))
            .ForMember(dest => dest.Timestamp, opt => opt.MapFrom(src => src.Timestamp))
            .ForMember(dest => dest.MerkleRoot, opt => opt.MapFrom(src => src.MerkleRoot))
            .ForMember(dest => dest.Nonce, opt => opt.MapFrom(src => src.Nonce))
            .ForMember(dest => dest.TransactionCount, opt => opt.MapFrom(src => src.TransactionCount))
            .ForMember(dest => dest.Size, opt => opt.MapFrom(src => src.Size))
            .ForMember(dest => dest.Version, opt => opt.MapFrom(src => src.Version))
            .ForMember(dest => dest.Bits, opt => opt.MapFrom(src => src.Bits))
            .ForMember(dest => dest.TotalFees, opt => opt.MapFrom(src => src.TotalFees))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
            .ForMember(dest => dest.Transactions, opt => opt.MapFrom(src => src.Transactions)).ReverseMap();
        
        CreateMap<TransactionEntity, TransactionModel>()
            .ForMember(dest => dest.BlockchainType, opt => opt.MapFrom(src => src.BlockchainType))
            .ForMember(dest => dest.Hash, opt => opt.MapFrom(src => src.Hash))
            .ForMember(dest => dest.BlockId, opt => opt.MapFrom(src => src.BlockId))
            .ForMember(dest => dest.Timestamp, opt => opt.MapFrom(src => src.Timestamp))
            .ForMember(dest => dest.TotalInput, opt => opt.MapFrom(src => src.TotalInput))
            .ForMember(dest => dest.TotalOutput, opt => opt.MapFrom(src => src.TotalOutput))
            .ForMember(dest => dest.Fee, opt => opt.MapFrom(src => src.Fee))
            .ForMember(dest => dest.InputCount, opt => opt.MapFrom(src => src.InputCount))
            .ForMember(dest => dest.OutputCount, opt => opt.MapFrom(src => src.OutputCount))
            .ForMember(dest => dest.Size, opt => opt.MapFrom(src => src.Size))
            .ForMember(dest => dest.Version, opt => opt.MapFrom(src => src.Version))
            .ForMember(dest => dest.LockTime, opt => opt.MapFrom(src => src.LockTime))
            .ForMember(dest => dest.Confirmed, opt => opt.MapFrom(src => src.Confirmed))
            .ForMember(dest => dest.Confirmations, opt => opt.MapFrom(src => src.Confirmations))
            .ForMember(dest => dest.Confidence, opt => opt.MapFrom(src => src.Confidence))
            .ForMember(dest => dest.ReceiveCount, opt => opt.MapFrom(src => src.ReceiveCount))
            .ForMember(dest => dest.ChangeAddress, opt => opt.MapFrom(src => src.ChangeAddress))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
            .ForMember(dest => dest.Block, opt => opt.Ignore())
            .ForMember(dest => dest.Inputs, opt => opt.Ignore())
            .ForMember(dest => dest.Outputs, opt => opt.Ignore()).ReverseMap();
        
        CreateMap<TransactionInputEntity, TransactionInputModel>()
            .ForMember(dest => dest.PreviousOutputTxHash, opt => opt.MapFrom(src => src.PreviousOutputTxHash))
            .ForMember(dest => dest.PreviousOutputIndex, opt => opt.MapFrom(src => src.PreviousOutputIndex))
            .ForMember(dest => dest.ScriptSig, opt => opt.MapFrom(src => src.ScriptSig))
            .ForMember(dest => dest.ScriptSigAsm, opt => opt.MapFrom(src => src.ScriptSigAsm))
            .ForMember(dest => dest.Witness, opt => opt.MapFrom(src => src.Witness))
            .ForMember(dest => dest.Sequence, opt => opt.MapFrom(src => src.Sequence))
            .ForMember(dest => dest.Addresses, opt => opt.MapFrom(src => src.Addresses))
            .ForMember(dest => dest.ScriptType, opt => opt.MapFrom(src => src.ScriptType))
            .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Value))
            .ForMember(dest => dest.Age, opt => opt.MapFrom(src => src.Age))
            .ForMember(dest => dest.WalletName, opt => opt.MapFrom(src => src.WalletName))
            .ForMember(dest => dest.WalletToken, opt => opt.MapFrom(src => src.WalletToken))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
            .ForMember(dest => dest.Transaction, opt => opt.MapFrom(src => src.Transaction)).ReverseMap();
        
        CreateMap<TransactionOutputEntity, TransactionOutputModel>()
            .ForMember(dest => dest.Index, opt => opt.MapFrom(src => src.Index))
            .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Value))
            .ForMember(dest => dest.ScriptPubKey, opt => opt.MapFrom(src => src.ScriptPubKey))
            .ForMember(dest => dest.ScriptPubKeyAsm, opt => opt.MapFrom(src => src.ScriptPubKeyAsm))
            .ForMember(dest => dest.ScriptPubKeyType, opt => opt.MapFrom(src => src.ScriptPubKeyType))
            .ForMember(dest => dest.Addresses, opt => opt.MapFrom(src => src.Addresses))
            .ForMember(dest => dest.SpentBy, opt => opt.MapFrom(src => src.SpentBy))
            .ForMember(dest => dest.Spent, opt => opt.MapFrom(src => src.Spent))
            .ForMember(dest => dest.SpentHeight, opt => opt.MapFrom(src => src.SpentHeight))
            .ForMember(dest => dest.SpentTime, opt => opt.MapFrom(src => src.SpentTime))
            .ForMember(dest => dest.DataHex, opt => opt.MapFrom(src => src.DataHex))
            .ForMember(dest => dest.DataString, opt => opt.MapFrom(src => src.DataString))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
            .ForMember(dest => dest.Transaction, opt => opt.MapFrom(src => src.Transaction)).ReverseMap();
    }
}