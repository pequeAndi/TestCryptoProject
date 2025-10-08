namespace BHS.Application.DTOs.Response;

public class BlockCypherAddressResponseDto
{
    public string Address { get; set; } = string.Empty;
    public long Balance { get; set; }
    public long TotalReceived { get; set; }
    public long TotalSent { get; set; }
    public int TransactionCount { get; set; }
}
