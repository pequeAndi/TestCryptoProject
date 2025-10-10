using BHS.Application.BlockCypher.Commands;
using BHS.Application.BlockCypher.WebHooks.Options;
using BHS.Application.WebHooks.Commands;
using BHS.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Options;

namespace BHS.WebAPI.Services;

public class WebHookSetupService(
    ILogger<WebHookSetupService> logger,
    IOptions<WebHookOptions> options,
    IMediator mediator) : IHostedService
{
    private readonly WebHookOptions _options = options.Value;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if(!_options.IsActive || !_options.AutoSetup)
        {
            logger.LogInformation("WebHook auto-setup is disabled. IsActive: {IsActive}, AutoSetup: {AutoSetup}", _options.IsActive, _options.AutoSetup);
            return;
        }

        logger.LogInformation("Starting WebHook auto-setup");

        try
        {
            var baseUrl = _options.BaseUrl;
            if (string.IsNullOrEmpty(baseUrl))
            {
                logger.LogWarning("WebHook BaseUrl is not configured, skipping auto-setup");
                return;
            }
            
            logger.LogInformation("Using BaseUrl: {BaseUrl} for WebHook registration", baseUrl);

            var networks = new[] { BlockchainType.Bitcoin, BlockchainType.Ethereum, BlockchainType.Litecoin, BlockchainType.Dash };

            foreach (var network in networks)
            {
                var result = await mediator.Send(new AddWebHookCommand(network, baseUrl), cancellationToken);
                
                if (result.Success)
                {
                    logger.LogInformation("Successfully set up {CreatedCount} WebHooks for {BlockchainType}", 
                        result.CreatedCount, network);
                }
                else
                {
                    logger.LogError("Failed to set up WebHooks for {BlockchainType}. Errors: {Errors}", 
                        network, string.Join(", ", result.Errors));
                }
                
                await Task.Delay(1000, cancellationToken);
            }

            logger.LogInformation("WebHook auto-setup completed successfully for all supported blockchains");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error during WebHook auto-setup");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("WebHook setup service is stopping");
        return Task.CompletedTask;
    }

}
