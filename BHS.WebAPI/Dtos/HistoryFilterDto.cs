using BHS.Domain.Enums;
using System.Globalization;

namespace BHS.WebAPI.Dtos;

public class HistoryFilterDto
{
    public BlockchainType? Type { get; set; }
    public DateTime? CreatedFrom { get; set; }
    public DateTime? CreatedTo { get; set; }
    
    public int PageNumber { get; set; }
    public int PageSize { get; set; }

    public static bool TryParse(string? value, out HistoryFilterDto? result)
    {
        result = null;
        
        if (string.IsNullOrEmpty(value))
        {
            result = new HistoryFilterDto();
            return true;
        }

        try
        {
            result = new HistoryFilterDto();
            return true;
        }
        catch
        {
            return false;
        }
    }
}