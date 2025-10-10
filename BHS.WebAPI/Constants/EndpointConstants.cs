namespace BHS.WebAPI.Constants;

internal static class EndpointConstants
{
    internal const string History = "api/history";
    internal const string Slash = "/";
    internal const string Public = "Public";
    internal const string Health = "/health";
    internal const string WeebHooks = "api/webhooks";
    internal const string BlockWebHook = "api/webhooks/{blockchainType}/new-block";
    internal const string TransactionWebHook = "api/webhooks/{blockchainType}/confirmed-tx";
}