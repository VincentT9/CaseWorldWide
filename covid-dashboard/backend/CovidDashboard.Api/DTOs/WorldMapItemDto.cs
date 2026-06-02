namespace CovidDashboard.Api.DTOs;

public class WorldMapItemDto
{
    public string Country { get; set; } = string.Empty;
    public string Iso3 { get; set; } = string.Empty;
    public decimal Lat { get; set; }
    public decimal Long { get; set; }
    public long Value { get; set; }
}
