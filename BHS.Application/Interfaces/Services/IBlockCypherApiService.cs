using BHS.Application.Blockchain.Models;
using BHS.Application.BlockCypher.Models;
using BHS.Domain.Enums;

namespace BHS.Application.Interfaces.Services;

public interface IBlockCypherApiService
{
    Task<BlockchainModel?> GetLatestBlockchainInfoAsync(BlockchainType blockchainType);
    Task<BlockModel?> GetBlockByHeightAsync(BlockchainType blockchainType, int height);
    Task<BlockModel?> GetBlockByHashAsync(BlockchainType blockchainType, string hash);
    Task<TransactionModel?> GetTransactionAsync(BlockchainType blockchainType, string transactionHash);
    Task<TransactionModel[]> GetBlockTransactionsAsync(BlockchainType blockchainType, string blockHash);
    
    Task<BlockModel> PollForBlockByHeightAsync(BlockchainType blockchainType, int height, int maxAttempts = 10, int delayMilliseconds = 2000);
    Task<BlockModel> PollForLatestBlockAsync(BlockchainType blockchainType, int minHeight, int maxAttempts = 10, int delayMilliseconds = 2000);
}