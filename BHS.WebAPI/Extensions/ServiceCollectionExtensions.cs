using AutoMapper;
using BHS.Application;
using BHS.BlockCypher;
using BHS.BlockCypher.Configuration;
using BHS.Persistence;
using BHS.WebAPI.Mapping;
using BHS.WebAPI.Options;
using BHS.WebAPI.Services;

namespace BHS.WebAPI.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<BlockCypherOptions>(configuration.GetSection(SyncOptions.SectionName));
        
        services.AddHostedService<WebHookSetupService>();
        
        services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

        services
            .AddApplicationDependencies(configuration)
            .AddPersistenceDependencies(configuration)
            .AddBlockCypher(configuration)
            .AddControllers();
    }
}