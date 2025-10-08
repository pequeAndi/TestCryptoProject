using BHS.BlockCypher.Configuration;
using BHS.BlockCypher.Constants;
using FluentValidation;

namespace BHS.BlockCypher;

public class BlockCypherOptionsValidator : AbstractValidator<BlockCypherOptions>
{
    private static readonly string[] ValidNetworks = 
    {
        BlockCypherNetworks.BitcoinMain,
        BlockCypherNetworks.BitcoinTest3,
        BlockCypherNetworks.EthereumMain,
        BlockCypherNetworks.LitecoinMain,
        BlockCypherNetworks.DashMain
    };

    public BlockCypherOptionsValidator()
    {
        RuleFor(x => x.BaseUrl)
            .NotEmpty()
            .Must(BeValidUrl)
            .WithMessage("BaseUrl must be a valid URL");

        RuleFor(x => x.Network)
            .NotEmpty()
            .Must(BeValidNetwork)
            .WithMessage($"Network must be one of: {string.Join(", ", ValidNetworks)}");

        RuleFor(x => x.TimeoutSeconds)
            .GreaterThan(0)
            .LessThanOrEqualTo(300)
            .WithMessage("TimeoutSeconds must be between 1 and 300");

        RuleFor(x => x.MaxRetryAttempts)
            .GreaterThanOrEqualTo(0)
            .LessThanOrEqualTo(10)
            .WithMessage("MaxRetryAttempts must be between 0 and 10");

        RuleFor(x => x.RetryDelaySeconds)
            .GreaterThanOrEqualTo(0)
            .LessThanOrEqualTo(60)
            .WithMessage("RetryDelaySeconds must be between 0 and 60");
    }

    private static bool BeValidUrl(string url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out var uri) && 
               (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }

    private static bool BeValidNetwork(string network)
    {
        return ValidNetworks.Contains(network);
    }
}
