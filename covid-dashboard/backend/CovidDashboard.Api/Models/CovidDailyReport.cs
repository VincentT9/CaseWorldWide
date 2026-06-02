namespace CovidDashboard.Api.Models;

public class CovidDailyReport
{
    public int ReportId { get; set; }

    public int CountryId { get; set; }
    public int? ProvinceId { get; set; }

    public DateTime ReportDate { get; set; }

    public int Confirmed { get; set; }
    public int Deaths { get; set; }
    public int Recovered { get; set; }
    public int Active { get; set; }
    public int DailyIncrease { get; set; }

    public decimal? CaseFatalityRate { get; set; }
    public decimal? RecoveryRate { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Country Country { get; set; } = null!;
    public Province? Province { get; set; }
}
