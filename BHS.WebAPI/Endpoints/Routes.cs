using BHS.WebAPI.Constants;

namespace BHS.WebAPI.Endpoints;

internal static class Routes
{
    internal static void RegisterEndpoints(this WebApplication app)
    {
        app.MapGroup(EndpointConstants.History).MapHistoryEndpoints().WithTags(EndpointConstants.Public);
        app.MapBlocksEndpoints();
        app.MapTransactionsEndpoints();
        app.MapWebHookEndpoints();
    }
}