using AutoMapper;
using BHS.Application.Blockchain.Models;
using BHS.Application.BlockCypher.Models;
using BHS.Application.BlockCypher.WebHooks.Models;
using BHS.BlockCypher.Models;
using BHS.BlockCypher.Responses;
using BHS.Domain.Entities;
using BHS.Domain.Entities.V2;

namespace BHS.BlockCypher.Mapping;

public class MappingProfile: Profile
{
    public MappingProfile()
    {
        // Block mappings
        CreateMap<BlockResponse, BHS.BlockCypher.Models.BlockModel>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.PreviousBlock, opt => opt.Ignore())
            .ForMember(dest => dest.NextBlocks, opt => opt.Ignore())
            .ForMember(dest => dest.Transactions, opt => opt.Ignore())
            .ForMember(dest => dest.Hash, opt => opt.MapFrom(src => src.Hash))
            .ForMember(dest => dest.Height, opt => opt.MapFrom(src => src.Height))
            .ForMember(dest => dest.PreviousBlockHash, opt => opt.MapFrom(src => src.PreviousBlock))
            .ForMember(dest => dest.Timestamp, opt => opt.MapFrom(src => src.Time))
            .ForMember(dest => dest.MerkleRoot, opt => opt.MapFrom(src => src.MerkleRoot))
            .ForMember(dest => dest.Nonce, opt => opt.MapFrom(src => src.Nonce))
            .ForMember(dest => dest.TransactionCount, opt => opt.MapFrom(src => src.TransactionCount))
            .ForMember(dest => dest.Size, opt => opt.MapFrom(src => src.Size))
            .ForMember(dest => dest.Version, opt => opt.MapFrom(src => src.Version))
            .ForMember(dest => dest.Bits, opt => opt.MapFrom(src => src.Bits.ToString()))
            .ForMember(dest => dest.TotalFees, opt => opt.MapFrom(src => src.Fees))
            .ForMember(dest => dest.TransactionIds, opt => opt.MapFrom(src => src.TransactionIds))
            .ForMember(dest => dest.NextTransactionIds, opt => opt.MapFrom(src => src.NextTransactionIds));
        
        // Blockchain response mappings
        CreateMap<BlockchainResponse, BlockchainModel>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Height, opt => opt.MapFrom(src => src.Height))
            .ForMember(dest => dest.Hash, opt => opt.MapFrom(src => src.Hash))
            .ForMember(dest => dest.Time, opt => opt.MapFrom(src => src.Time))
            .ForMember(dest => dest.LatestUrl, opt => opt.MapFrom(src => src.LatestUrl))
            .ForMember(dest => dest.PreviousHash, opt => opt.MapFrom(src => src.PreviousHash))
            .ForMember(dest => dest.PreviousUrl, opt => opt.MapFrom(src => src.PreviousUrl))
            .ForMember(dest => dest.PeerCount, opt => opt.MapFrom(src => src.PeerCount))
            .ForMember(dest => dest.UnconfirmedCount, opt => opt.MapFrom(src => src.UnconfirmedCount))
            .ForMember(dest => dest.HighFeePerKb, opt => opt.MapFrom(src => src.HighFeePerKb))
            .ForMember(dest => dest.MediumFeePerKb, opt => opt.MapFrom(src => src.MediumFeePerKb))
            .ForMember(dest => dest.LowFeePerKb, opt => opt.MapFrom(src => src.LowFeePerKb))
            .ForMember(dest => dest.LastForkHeight, opt => opt.MapFrom(src => src.LastForkHeight))
            .ForMember(dest => dest.LastForkHash, opt => opt.MapFrom(src => src.LastForkHash))
            .ForMember(dest => dest.LatestBlock, opt => opt.MapFrom(src => new BHS.BlockCypher.Models.BlockModel
            {
                Hash = src.Hash,
                Height = src.Height,
                PreviousBlockHash = src.PreviousHash,
                Timestamp = src.Time,
                // Set default values for other properties since they're not in the blockchain response
                MerkleRoot = string.Empty,
                Nonce = 0,
                TransactionCount = 0,
                Size = 0,
                Version = 0,
                Bits = string.Empty,
                TotalFees = 0,
                CreatedAt = DateTime.UtcNow
            }));
        
        // Transaction mappings
        CreateMap<TransactionResponse, TransactionModel>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.Block, opt => opt.Ignore())
            .ForMember(dest => dest.Inputs, opt => opt.Ignore())
            .ForMember(dest => dest.Outputs, opt => opt.Ignore())
            .ForMember(dest => dest.Hash, opt => opt.MapFrom(src => src.Hash))
            .ForMember(dest => dest.Timestamp, opt => opt.MapFrom(src => src.Confirmed ?? src.Received ?? DateTime.UtcNow))
            .ForMember(dest => dest.TotalInput, opt => opt.MapFrom(src => src.Total))
            .ForMember(dest => dest.TotalOutput, opt => opt.MapFrom(src => src.Total))
            .ForMember(dest => dest.Fee, opt => opt.MapFrom(src => src.Fees))
            .ForMember(dest => dest.InputCount, opt => opt.MapFrom(src => src.InputCount))
            .ForMember(dest => dest.OutputCount, opt => opt.MapFrom(src => src.OutputCount))
            .ForMember(dest => dest.Size, opt => opt.MapFrom(src => src.Size))
            .ForMember(dest => dest.Version, opt => opt.MapFrom(src => src.Version))
            .ForMember(dest => dest.LockTime, opt => opt.MapFrom(src => src.LockTime.ToString()))
            .ForMember(dest => dest.Confirmed, opt => opt.MapFrom(src => src.Confirmed.HasValue))
            .ForMember(dest => dest.Confirmations, opt => opt.MapFrom(src => src.Confirmations))
            .ForMember(dest => dest.Confidence, opt => opt.MapFrom(src => (decimal)src.Confidence))
            .ForMember(dest => dest.ReceiveCount, opt => opt.MapFrom(src => src.ReceiveCount.ToString()))
            .ForMember(dest => dest.ChangeAddress, opt => opt.MapFrom(src => src.ChangeAddress))
            .ForMember(dest => dest.BlockIndex, opt => opt.MapFrom(src => src.BlockIndex))
            .ForMember(dest => dest.OptInRbf, opt => opt.MapFrom(src => src.OptInRbf))
            .ForMember(dest => dest.DoubleOf, opt => opt.MapFrom(src => src.DoubleOf))
            .ForMember(dest => dest.DataProtocol, opt => opt.MapFrom(src => src.DataProtocol))
            .ForMember(dest => dest.Hex, opt => opt.MapFrom(src => src.Hex))
            .ForMember(dest => dest.NextInputs, opt => opt.MapFrom(src => src.NextInputs))
            .ForMember(dest => dest.NextOutputs, opt => opt.MapFrom(src => src.NextOutputs));
        
        // TransactionInput mappings
        CreateMap<TransactionInputResponse, TransactionInputModel>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.Transaction, opt => opt.Ignore())
            .ForMember(dest => dest.PreviousOutputTxHash, opt => opt.MapFrom(src => src.PreviousHash))
            .ForMember(dest => dest.PreviousOutputIndex, opt => opt.MapFrom(src => src.OutputIndex))
            .ForMember(dest => dest.ScriptSig, opt => opt.MapFrom(src => src.Script))
            .ForMember(dest => dest.ScriptSigAsm, opt => opt.MapFrom(src => src.ScriptType))
            .ForMember(dest => dest.Witness, opt => opt.MapFrom(src => Array.Empty<string>()))
            .ForMember(dest => dest.Sequence, opt => opt.MapFrom(src => src.Sequence))
            .ForMember(dest => dest.Addresses, opt => opt.MapFrom(src => string.Join(",", src.Addresses)))
            .ForMember(dest => dest.ScriptType, opt => opt.MapFrom(src => src.ScriptType))
            .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.OutputValue))
            .ForMember(dest => dest.Age, opt => opt.MapFrom(src => src.Age))
            .ForMember(dest => dest.WalletName, opt => opt.MapFrom(src => src.WalletName))
            .ForMember(dest => dest.WalletToken, opt => opt.MapFrom(src => src.WalletToken));
        
        // TransactionOutput mappings
        CreateMap<TransactionOutputResponse, TransactionOutputModel>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.Transaction, opt => opt.Ignore())
            .ForMember(dest => dest.Index, opt => opt.MapFrom(src => 0)) // Default index since not in response
            .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Value))
            .ForMember(dest => dest.ScriptPubKey, opt => opt.MapFrom(src => src.Script))
            .ForMember(dest => dest.ScriptPubKeyAsm, opt => opt.MapFrom(src => src.ScriptType))
            .ForMember(dest => dest.ScriptPubKeyType, opt => opt.MapFrom(src => src.ScriptType))
            .ForMember(dest => dest.Addresses, opt => opt.MapFrom(src => src.Addresses))
            .ForMember(dest => dest.SpentBy, opt => opt.MapFrom(src => src.SpentBy))
            .ForMember(dest => dest.Spent, opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.SpentBy)))
            .ForMember(dest => dest.SpentHeight, opt => opt.MapFrom(src => 0)) // Default since not in response
            .ForMember(dest => dest.SpentTime, opt => opt.MapFrom(src => (DateTime?)null)) // Default since not in response
            .ForMember(dest => dest.DataHex, opt => opt.MapFrom(src => src.DataHex))
            .ForMember(dest => dest.DataString, opt => opt.MapFrom(src => src.DataString));
        // // ===== MODEL TO ENTITY MAPPINGS =====
        //
        // // Block Model to Block Entity
        CreateMap<BHS.BlockCypher.Models.BlockModel, BlockEntity>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.BlockchainType, opt => opt.Ignore())            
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
            .ForMember(dest => dest.Transactions, opt => opt.Ignore());
        //
        // Transaction Model to Transaction Entity
        CreateMap<TransactionModel, TransactionEntity>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.BlockId, opt => opt.Ignore())            
            .ForMember(dest => dest.BlockchainType, opt => opt.Ignore())            .ForMember(dest => dest.Hash, opt => opt.MapFrom(src => src.Hash))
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
            .ForMember(dest => dest.BlockIndex, opt => opt.MapFrom(src => src.BlockIndex))
            .ForMember(dest => dest.OptInRbf, opt => opt.MapFrom(src => src.OptInRbf))
            .ForMember(dest => dest.DoubleOf, opt => opt.MapFrom(src => src.DoubleOf))
            .ForMember(dest => dest.DataProtocol, opt => opt.MapFrom(src => src.DataProtocol))
            .ForMember(dest => dest.Hex, opt => opt.MapFrom(src => src.Hex))
            .ForMember(dest => dest.NextInputs, opt => opt.MapFrom(src => src.NextInputs))
            .ForMember(dest => dest.NextOutputs, opt => opt.MapFrom(src => src.NextOutputs))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
            .ForMember(dest => dest.Block, opt => opt.Ignore())
            .ForMember(dest => dest.Inputs, opt => opt.Ignore())
            .ForMember(dest => dest.Outputs, opt => opt.Ignore());
        //     .ForMember(dest => dest.Inputs, opt => opt.MapFrom(src => src.Inputs))
        //     .ForMember(dest => dest.Outputs, opt => opt.MapFrom(src => src.Outputs));
        //
        // TransactionInput Model to TransactionInput Entity
        CreateMap<TransactionInputModel, TransactionInputEntity>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.TransactionId, opt => opt.Ignore())            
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
            .ForMember(dest => dest.Transaction, opt => opt.Ignore());

        // TransactionOutput Model to TransactionOutput Entity
        CreateMap<TransactionOutputModel, TransactionOutputEntity>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.TransactionId, opt => opt.Ignore())            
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
            .ForMember(dest => dest.Transaction, opt => opt.Ignore());

        CreateMap<WebHookEventResponse, WebHookEventModel>();
        CreateMap<CreateWebHookModel, CreateWebHookRequest>();
    }
}