using BHS.BlockCypher.Configuration;
using BHS.Application.Interfaces.Services;
using Microsoft.Extensions.Options;

namespace BHS.BlockCypher.Services;

public class BlockCypherUrlBuilder : IBlockCypherUrlBuilder
{
    private readonly BlockCypherOptions _options;

    public BlockCypherUrlBuilder(IOptions<BlockCypherOptions> options)
    {
        _options = options.Value;
    }

    public string BuildAddressUrl(string address)
    {
        return $"{_options.Network}/addrs/{address}";
    }

    public string BuildBlockByHeightUrl(int blockHeight)
    {
        return $"{_options.Network}/blocks/{blockHeight}";
    }

    public string BuildBlockByHashUrl(string blockHash)
    {
        return $"{_options.Network}/blocks/{blockHash}";
    }

    public string BuildAddressTransactionsUrl(string address, int limit = 50)
    {
        return $"{_options.Network}/addrs/{address}/txs?limit={limit}";
    }
}
