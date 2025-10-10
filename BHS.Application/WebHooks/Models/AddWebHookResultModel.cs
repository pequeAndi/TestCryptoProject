namespace BHS.Application.BlockCypher.WebHooks.Models;

public class AddWebHookResultModel
{
    public bool Success { get; set; }
    public int CreatedCount { get; set; }
    public List<string> Errors { get; init; } = [];
    public List<string> CreatedWebHookIds { get; set; } = [];
}