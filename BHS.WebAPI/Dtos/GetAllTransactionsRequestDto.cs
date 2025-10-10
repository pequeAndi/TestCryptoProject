namespace BHS.WebAPI.Dtos;

public sealed class GetAllTransactionsRequestDto
{
    public string? SearchTerm { get; set; }
    public string? BlockchainType { get; set; }
}
