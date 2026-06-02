namespace CovidDashboard.Api.Models;

public class Country
{
    public int CountryId { get; set; }

    public string CountryName { get; set; } = string.Empty;
    public string? CountryCode { get; set; }
    public string? Iso2 { get; set; }
    public string? Iso3 { get; set; }

    public decimal? Lat { get; set; }
    public decimal? Long { get; set; }

    public string? Region { get; set; }

    public ICollection<Province> Provinces { get; set; } = new List<Province>();
    public ICollection<CovidDailyReport> CovidDailyReports { get; set; } = new List<CovidDailyReport>();
}
