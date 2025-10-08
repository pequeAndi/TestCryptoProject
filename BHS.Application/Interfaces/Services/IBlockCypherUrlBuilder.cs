namespace BHS.Application.Interfaces.Services;

public interface IBlockCypherUrlBuilder
{
    string BuildAddressUrl(string address);
    string BuildBlockByHeightUrl(int blockHeight);
    string BuildBlockByHashUrl(string blockHash);
    string BuildAddressTransactionsUrl(string address, int limit = 50);
}
