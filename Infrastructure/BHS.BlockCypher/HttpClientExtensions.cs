using BHS.BlockCypher.Configuration;
using BHS.BlockCypher.Constants;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace BHS.BlockCypher.Infrastructure;

public static class HttpClientExtensions
{
    public static IServiceCollection AddBlockCypherHttpClient(this IServiceCollection services)
    {
        services.AddHttpClient(BlockCypherConstants.HttpClientName, (serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<BlockCypherOptions>>().Value;
            
            client.BaseAddress = new Uri(options.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
            
            if (!string.IsNullOrEmpty(options.Token))
            {
                client.DefaultRequestHeaders.Add(BlockCypherConstants.AuthorizationHeader, 
                    $"{BlockCypherConstants.BearerPrefix}{options.Token}");
            }
            
            client.DefaultRequestHeaders.Add("User-Agent", BlockCypherConstants.UserAgent);
        });

        return services;
    }

}
