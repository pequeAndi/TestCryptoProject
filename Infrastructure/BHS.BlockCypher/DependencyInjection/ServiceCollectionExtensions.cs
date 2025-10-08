using BHS.BlockCypher.Configuration;
using BHS.Application.Interfaces.Services;
using BHS.BlockCypher.Constants;
using BHS.BlockCypher.Infrastructure;
using BHS.BlockCypher.Services;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BHS.BlockCypher.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddBlockCypher(this IServiceCollection services, IConfiguration configuration)
    {
        return services
            .Configure<BlockCypherOptions>(configuration.GetSection(BlockCypherOptions.SectionName))
            .AddSingleton<IValidator<BlockCypherOptions>, BlockCypherOptionsValidator>()
            .AddBlockCypherHttpClient()
            .AddScoped<IHttpClientService>(provider =>
            {
                var httpClientFactory = provider.GetRequiredService<IHttpClientFactory>();
                var httpClient = httpClientFactory.CreateClient(BlockCypherConstants.HttpClientName);
                var logger = provider.GetRequiredService<ILogger<HttpClientService>>();
                
                return new HttpClientService(httpClient, logger);
            })
            .AddScoped<IBlockCypherUrlBuilder, BlockCypherUrlBuilder>()
            .AddScoped<IBlockCypherService, BlockCypherService>();
    }
}
