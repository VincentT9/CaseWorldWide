namespace CovidDashboard.Api.DTOs;

public class WorldSummaryDto
{
    public long Confirmed { get; set; }
    public long Deaths { get; set; }
    public long Recovered { get; set; }
    public long Active { get; set; }
    public long DailyIncrease { get; set; }
}
