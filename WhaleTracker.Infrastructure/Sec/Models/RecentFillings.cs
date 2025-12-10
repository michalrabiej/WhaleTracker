namespace WhaleTracker.Infrastructure.Sec.Models;

public class RecentFilings
{
    public string[] AccessionNumber { get; set; } = Array.Empty<string>();
    public string[] FilingDate { get; set; } = Array.Empty<string>();
    public string[] Form { get; set; } = Array.Empty<string>();
}