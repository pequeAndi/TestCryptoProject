namespace BHS.Application.DTOs.BlockCypher;

public class BlockCypherBlockDto
{
    public string Hash { get; set; } = string.Empty;
    public int Height { get; set; }
    public string Chain { get; set; } = string.Empty;
    public string Total { get; set; } = string.Empty;
    public int Fees { get; set; }
    public string Nonce { get; set; } = string.Empty;
    public int NTx { get; set; }
    public int Size { get; set; }
    public string BlockIndex { get; set; } = string.Empty;
    public DateTime Time { get; set; }
    public DateTime ReceivedTime { get; set; }
    public string RelayedBy { get; set; } = string.Empty;
    public string Bits { get; set; } = string.Empty;
    public string MerkleRoot { get; set; } = string.Empty;
    public string Uncles { get; set; } = string.Empty;
    public string PreviousHash { get; set; } = string.Empty;
    public string NextHash { get; set; } = string.Empty;
    public List<string> TxHashes { get; set; } = new();
}
