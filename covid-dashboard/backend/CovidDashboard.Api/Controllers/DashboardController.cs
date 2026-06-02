using CovidDashboard.Api.Data;
using CovidDashboard.Api.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CovidDashboard.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
public class DashboardController : ControllerBase
{
    private static readonly string[] AllowedMetrics =
    [
        "confirmed",
        "active",
        "recovered",
        "deaths",
        "dailyIncrease"
    ];

    private readonly CovidDbContext _context;

    public DashboardController(CovidDbContext context)
    {
        _context = context;
    }

    [HttpGet("world-summary")]
    public async Task<ActionResult<WorldSummaryDto>> GetWorldSummary()
    {
        var latestDate = await GetLatestReportDateAsync();

        if (latestDate is null)
        {
            return Ok(new WorldSummaryDto());
        }

        var summary = await _context.CovidDailyReports
            .AsNoTracking()
            .Where(x => x.ReportDate == latestDate.Value)
            .GroupBy(_ => 1)
            .Select(g => new WorldSummaryDto
            {
                Confirmed = g.Sum(x => (long)x.Confirmed),
                Deaths = g.Sum(x => (long)x.Deaths),
                Recovered = g.Sum(x => (long)x.Recovered),
                Active = g.Sum(x => (long)x.Active),
                DailyIncrease = g.Sum(x => (long)x.DailyIncrease)
            })
            .SingleOrDefaultAsync();

        return Ok(summary ?? new WorldSummaryDto());
    }

    [HttpGet("treemap")]
    public async Task<ActionResult<IEnumerable<TreemapItemDto>>> GetTreemap([FromQuery] string type = "confirmed")
    {
        var metric = NormalizeMetric(type);

        if (metric is null)
        {
            return BadRequest(new { message = $"Invalid metric. Allowed values: {string.Join(", ", AllowedMetrics)}" });
        }

        var rows = await GetCountryMetricRowsAsync();
        var total = rows.Sum(x => SelectMetricValue(x, metric));

        var data = rows
            .Select(x =>
            {
                var value = SelectMetricValue(x, metric);

                return new TreemapItemDto
                {
                    Country = x.Country,
                    Value = value,
                    Percent = total == 0 ? 0 : Math.Round((decimal)value / total * 100m, 2)
                };
            })
            .OrderByDescending(x => x.Value)
            .ToList();

        return Ok(data);
    }

    [HttpGet("world-map")]
    public async Task<ActionResult<IEnumerable<WorldMapItemDto>>> GetWorldMap([FromQuery] string type = "confirmed")
    {
        var metric = NormalizeMetric(type);

        if (metric is null)
        {
            return BadRequest(new { message = $"Invalid metric. Allowed values: {string.Join(", ", AllowedMetrics)}" });
        }

        var rows = await GetCountryMetricRowsAsync();
        var data = rows
            .Select(x => new WorldMapItemDto
            {
                Country = x.Country,
                Iso3 = x.Iso3,
                Lat = x.Lat,
                Long = x.Long,
                Value = SelectMetricValue(x, metric)
            })
            .OrderByDescending(x => x.Value)
            .ToList();

        return Ok(data);
    }

    private async Task<DateTime?> GetLatestReportDateAsync()
    {
        return await _context.CovidDailyReports
            .AsNoTracking()
            .MaxAsync(x => (DateTime?)x.ReportDate);
    }

    private async Task<List<CountryMetricRow>> GetCountryMetricRowsAsync()
    {
        var latestDate = await GetLatestReportDateAsync();

        if (latestDate is null)
        {
            return [];
        }

        return await _context.CovidDailyReports
            .AsNoTracking()
            .Where(x => x.ReportDate == latestDate.Value)
            .GroupBy(x => new
            {
                x.Country.CountryName,
                x.Country.Iso3,
                x.Country.Lat,
                x.Country.Long
            })
            .Select(g => new CountryMetricRow
            {
                Country = g.Key.CountryName,
                Iso3 = g.Key.Iso3 ?? string.Empty,
                Lat = g.Key.Lat ?? 0,
                Long = g.Key.Long ?? 0,
                Confirmed = g.Sum(x => (long)x.Confirmed),
                Active = g.Sum(x => (long)x.Active),
                Recovered = g.Sum(x => (long)x.Recovered),
                Deaths = g.Sum(x => (long)x.Deaths),
                DailyIncrease = g.Sum(x => (long)x.DailyIncrease)
            })
            .ToListAsync();
    }

    private static string? NormalizeMetric(string type)
    {
        return type.Trim().ToLowerInvariant() switch
        {
            "confirmed" => "confirmed",
            "active" => "active",
            "recovered" => "recovered",
            "deaths" => "deaths",
            "dailyincrease" => "dailyIncrease",
            _ => null
        };
    }

    private static long SelectMetricValue(CountryMetricRow row, string metric)
    {
        return metric switch
        {
            "confirmed" => row.Confirmed,
            "active" => row.Active,
            "recovered" => row.Recovered,
            "deaths" => row.Deaths,
            "dailyIncrease" => row.DailyIncrease,
            _ => row.Confirmed
        };
    }

    private sealed class CountryMetricRow
    {
        public string Country { get; set; } = string.Empty;
        public string Iso3 { get; set; } = string.Empty;
        public decimal Lat { get; set; }
        public decimal Long { get; set; }
        public long Confirmed { get; set; }
        public long Active { get; set; }
        public long Recovered { get; set; }
        public long Deaths { get; set; }
        public long DailyIncrease { get; set; }
    }
}
