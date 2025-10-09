using AutoMapper;
using BHS.Application.BlockCypher.Models;
using BHS.Application.Interfaces.Repositories;
using BHS.Application.Interfaces.Services;
using BHS.Domain.Entities.V2;
using BHS.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace BHS.Application.BlockCypher.Commands;

public sealed record SyncAllBlockchainsCommand() : IRequest<SyncResult>;

public sealed class SyncAllBlockchainsCommandHandler : IRequestHandler<SyncAllBlockchainsCommand, SyncResult>
{
    private readonly IBlockchainSyncService _syncService;
    private readonly ILogger<SyncAllBlockchainsCommandHandler> _logger;

    public SyncAllBlockchainsCommandHandler(
        IBlockchainSyncService syncService,
        ILogger<SyncAllBlockchainsCommandHandler> logger)
    {
        _syncService = syncService;
        _logger = logger;
    }

    public async Task<SyncResult> Handle(SyncAllBlockchainsCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Starting sync for all blockchains");
        
        var totalResult = new SyncResult
        {
            Success = true,
            StartTime = DateTime.UtcNow
        };

        var blockchains = Enum.GetValues<BlockchainType>();
        
        foreach (var blockchainType in blockchains)
        {
            try
            {
                var blockchainResult = await _syncService.SyncBlockchainAsync(blockchainType, cancellationToken);
                
                totalResult.BlocksAdded += blockchainResult.BlocksAdded;
                totalResult.TransactionsAdded += blockchainResult.TransactionsAdded;
                
                if (!blockchainResult.Success)
                {
                    totalResult.Success = false;
                    totalResult.Errors.AddRange(blockchainResult.Errors);
                }
                
                _logger.LogInformation("Sync completed for {BlockchainType}: {BlocksAdded} blocks, {TransactionsAdded} transactions", 
                    blockchainType, blockchainResult.BlocksAdded, blockchainResult.TransactionsAdded);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error syncing {BlockchainType}", blockchainType);
                totalResult.Success = false;
                totalResult.Errors.Add($"Error syncing {blockchainType}: {ex.Message}");
            }
        }

        totalResult.Duration = DateTime.UtcNow - totalResult.StartTime;
        
        _logger.LogInformation("All blockchains sync completed. Total: {BlocksAdded} blocks, {TransactionsAdded} transactions, Duration: {Duration}",
            totalResult.BlocksAdded, totalResult.TransactionsAdded, totalResult.Duration);

        return totalResult;
    }
}