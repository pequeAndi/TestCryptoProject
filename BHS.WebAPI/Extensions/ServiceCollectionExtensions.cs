using BHS.Application;
using BHS.BlockCypher;
using BHS.BlockCypher.Configuration;
using BHS.Persistence;
using BHS.WebAPI.Options;
using BHS.WebAPI.Scheduler;

namespace BHS.WebAPI.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<BlockCypherOptions>(configuration.GetSection(SyncOptions.SectionName));
        services.AddHostedService<SyncBlocksJob>();
        services
            .AddApplicationDependencies()
            .AddPersistenceDependencies(configuration)
            .AddBlockCypher(configuration);
    }
}