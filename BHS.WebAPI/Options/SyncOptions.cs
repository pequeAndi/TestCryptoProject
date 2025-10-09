namespace BHS.WebAPI.Options;

public class SyncOptions
{
    public const string SectionName = "SyncConfigurations";
    public int? StartBlockHeight { get; set; }   
    public int? BlocksToFetch { get; set; }      
    public int SyncIntervalSeconds { get; set; } = 300;
    public bool IsActive { get; set; } = false;
}