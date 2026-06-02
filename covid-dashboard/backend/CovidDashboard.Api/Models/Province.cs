namespace CovidDashboard.Api.Models;

public class Province
{
    public int ProvinceId { get; set; }

    public int CountryId { get; set; }
    public string ProvinceName { get; set; } = string.Empty;

    public decimal? Lat { get; set; }
    public decimal? Long { get; set; }

    public Country Country { get; set; } = null!;
    public ICollection<CovidDailyReport> CovidDailyReports { get; set; } = new List<CovidDailyReport>();
}
