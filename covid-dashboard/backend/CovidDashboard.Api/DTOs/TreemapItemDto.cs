namespace CovidDashboard.Api.DTOs;

public class TreemapItemDto
{
    public string Country { get; set; } = string.Empty;
    public long Value { get; set; }
    public decimal Percent { get; set; }
}
