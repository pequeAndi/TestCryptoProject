using BHS.Application;
using BHS.BlockCypher.DependencyInjection;
using BHS.Persistence;

namespace BHS.WebAPI.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddApplicationDependencies()
            .AddPersistenceDependencies(configuration)
            .AddBlockCypher(configuration);
    }
}