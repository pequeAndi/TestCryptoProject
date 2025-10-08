namespace BHS.Application.DTOs.Response;

public class BlockCypherBlockResponseDto
{
    public string Hash { get; set; } = string.Empty;
    public int Height { get; set; }
    public DateTime Time { get; set; }
    public int TransactionCount { get; set; }
    public int Size { get; set; }
}
