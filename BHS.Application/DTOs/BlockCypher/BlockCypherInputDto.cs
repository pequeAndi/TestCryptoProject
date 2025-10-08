namespace BHS.Application.DTOs.BlockCypher;

public class BlockCypherInputDto
{
    public long Value { get; set; }
    public string Address { get; set; } = string.Empty;
    public string Script { get; set; } = string.Empty;
    public int Sequence { get; set; }
}
