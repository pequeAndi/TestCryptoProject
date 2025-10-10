namespace BHS.WebAPI.Dtos;

public sealed class GetBlocksRequestDto
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SearchTerm { get; set; }
    public string? BlockchainType { get; set; }
}
