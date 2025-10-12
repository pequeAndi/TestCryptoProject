using BHS.Application.Interfaces.Services;
using BHS.BlockCypher.Configuration;
using BHS.BlockCypher.Constants;
using BHS.BlockCypher.Mapping;
using BHS.BlockCypher.Services;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BHS.BlockCypher;

public static class DependencyInjection
{
    public static IServiceCollection AddBlockCypher(this IServiceCollection services, IConfiguration configuration)
    {
        return services
            .Configure<BlockCypherOptions>(configuration.GetSection(BlockCypherOptions.SectionName))
            .Configure<RetryOptions>(configuration.GetSection(RetryOptions.SectionName))
            .AddSingleton<IValidator<BlockCypherOptions>, BlockCypherOptionsValidator>()
            .AddAutoMapper(_ => { }, typeof(MappingProfile))
            .AddBlockCypherHttpClient()
            .AddScoped<IRetryService, RetryService>()
            .AddScoped<IPollingService, PollingService>()
            .AddScoped<IHttpClientService>(provider =>
            {
                var httpClientFactory = provider.GetRequiredService<IHttpClientFactory>();
                var httpClient = httpClientFactory.CreateClient(BlockCypherConstants.HttpClientName);
                var logger = provider.GetRequiredService<ILogger<HttpClientService>>();

                return new HttpClientService(httpClient, logger);
            })
            .AddScoped<IBlockCypherUrlBuilder, BlockCypherUrlBuilder>()
            .AddScoped<IBlockCypherApiService, BlockCypherApiService>()
            .AddSingleton<IWebHookService, WebHookService>();
    }
}
