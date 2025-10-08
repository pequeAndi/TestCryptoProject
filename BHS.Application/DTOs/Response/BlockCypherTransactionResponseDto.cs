namespace BHS.Application.DTOs.Response;

public class BlockCypherTransactionResponseDto
{
    public string Hash { get; set; } = string.Empty;
    public int BlockHeight { get; set; }
    public DateTime Confirmed { get; set; }
    public long Total { get; set; }
    public long Fees { get; set; }
}
