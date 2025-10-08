namespace BHS.Domain.Entities;

public class AddressEntity : BaseEntity
{
    public string Address { get; set; } = string.Empty;
    public long Balance { get; set; }
    public long TotalReceived { get; set; }
    public long TotalSent { get; set; }
    public int TransactionCount { get; set; }
    public string Network { get; set; } = string.Empty;
    public DateTime LastUpdated { get; set; }
}
