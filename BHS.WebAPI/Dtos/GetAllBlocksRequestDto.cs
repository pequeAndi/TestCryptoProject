namespace BHS.WebAPI.Dtos;

public sealed class GetAllBlocksRequestDto
{
    public string? SearchTerm { get; set; }
    public string? BlockchainType { get; set; }
}
