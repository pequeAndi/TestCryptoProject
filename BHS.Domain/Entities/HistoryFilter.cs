using BHS.Domain.Enums;

namespace BHS.Domain.Entities;

public class HistoryFilter
{
    public BlockchainType? Type { get; set; }
    public DateTime? CreatedFrom { get; set; }
    public DateTime? CreatedTo { get; set; }
    
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}