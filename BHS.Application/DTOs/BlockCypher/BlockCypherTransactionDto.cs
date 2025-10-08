namespace BHS.Application.DTOs.BlockCypher;

public class BlockCypherTransactionDto
{
    public string Hash { get; set; } = string.Empty;
    public int BlockHeight { get; set; }
    public string BlockHash { get; set; } = string.Empty;
    public DateTime Confirmed { get; set; }
    public DateTime Received { get; set; }
    public long Total { get; set; }
    public long Fees { get; set; }
    public List<BlockCypherInputDto> Inputs { get; set; } = new();
    public List<BlockCypherOutputDto> Outputs { get; set; } = new();
}
