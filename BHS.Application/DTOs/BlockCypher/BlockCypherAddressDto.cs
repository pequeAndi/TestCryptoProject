namespace BHS.Application.DTOs.BlockCypher;

public class BlockCypherAddressDto
{
    public string Address { get; set; } = string.Empty;
    public long TotalReceived { get; set; }
    public long TotalSent { get; set; }
    public long Balance { get; set; }
    public long UnconfirmedBalance { get; set; }
    public long FinalBalance { get; set; }
    public int NTx { get; set; }
    public int UnconfirmedNTx { get; set; }
    public int FinalNTx { get; set; }
    public List<BlockCypherTransactionDto> Txs { get; set; } = new();
}
