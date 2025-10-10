using BHS.Application.BlockCypher.WebHooks.Models;
using BHS.Application.Interfaces.Services;
using BHS.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;

namespace BHS.Application.WebHooks.Commands;

public sealed record AddWebHookCommand(BlockchainType Network, string BaseUrl) : IRequest<AddWebHookResultModel>;

public sealed class AddWebHookCommandHandler(IWebHookService webHookService, ILogger<AddWebHookCommandHandler> logger)
    : IRequestHandler<AddWebHookCommand, AddWebHookResultModel>
{

    public async Task<AddWebHookResultModel> Handle(AddWebHookCommand command, CancellationToken cancellationToken)
    {
        var result = new AddWebHookResultModel
        {
            Success = true
        };

        try
        {
            var url = $"{command.BaseUrl}/api/webhooks/{command.Network}";
            logger.LogInformation("Adding webhooks for network {BlockchainType}", command.Network);

            var existingWebHooks = (await webHookService.GetWebHooksAsync(command.Network, cancellationToken)).ToList();
            var existingEvents = existingWebHooks.Select(w => w.Event).ToHashSet();

            logger.LogInformation("Found {Count} existing WebHooks for {BlockchainType}: {Events}",
                existingWebHooks.Count, command.Network, string.Join(", ", existingEvents));

            if (!existingEvents.Contains("new-block"))
            {
                var blockWebHook = await webHookService.CreateWebHookAsync(
                    command.Network, BuildWebHookCreateModel("new-block", url),
                    cancellationToken);

                if (blockWebHook != null)
                {
                    logger.LogInformation("Created new-block WebHook {WebHookId} for {BlockchainType}",
                        blockWebHook.Id, command.Network);
                    result.CreatedCount++;
                    result.CreatedWebHookIds.Add(blockWebHook!.Id);
                }
            }
            else
            {
                logger.LogInformation("new-block WebHook already exists for {BlockchainType}", command.Network);
            }

            if (!existingEvents.Contains("confirmed-tx"))
            {
                var transactionEWbHook = await webHookService.CreateWebHookAsync(
                    command.Network, BuildWebHookCreateModel("confirmed-tx", url),
                    cancellationToken);

                if (transactionEWbHook != null)
                {
                    logger.LogInformation("Created confirmed-tx WebHook {WebHookId} for {BlockchainType}",
                        transactionEWbHook.Id, command.Network);
                    result.CreatedCount++;
                    result.CreatedWebHookIds.Add(transactionEWbHook.Id);
                }
            }
            else
            {
                logger.LogInformation("confirmed-tx WebHook already exists for {BlockchainType}", command.Network);
            }

        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error during WebHook auto-setup");
            result.Success = false;
            result.Errors.Add($"Error setting up WebHooks for {command.Network}: {ex.Message}");
        }

        return result;
    }

    private CreateWebHookModel BuildWebHookCreateModel(string eventName, string url)
        => new()
        {
            Event = eventName,
            Url = $"{url}/{eventName}",
        };
}