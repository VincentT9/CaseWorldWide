using CovidDashboard.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CovidDashboard.Api.Data;

public static class DbSeeder
{
    private static readonly DateTime LatestReportDate = new(2021, 12, 27, 0, 0, 0, DateTimeKind.Utc);

    public static async Task SeedAsync(CovidDbContext context)
    {
        if (await context.Countries.AnyAsync())
        {
            return;
        }

        var countries = GetCountrySeeds()
            .Select(x => new Country
            {
                CountryName = x.Name,
                CountryCode = x.Iso2,
                Iso2 = x.Iso2,
                Iso3 = x.Iso3,
                Lat = x.Lat,
                Long = x.Long,
                Region = x.Region
            })
            .ToList();

        await context.Countries.AddRangeAsync(countries);
        await context.SaveChangesAsync();

        var seedsByName = GetCountrySeeds().ToDictionary(x => x.Name);
        var reports = new List<CovidDailyReport>();

        foreach (var country in countries)
        {
            var seed = seedsByName[country.CountryName];
            reports.AddRange(CreateReports(country.CountryId, seed));
        }

        await context.CovidDailyReports.AddRangeAsync(reports);
        await context.DataImportLogs.AddAsync(new DataImportLog
        {
            FileName = "sample-covid-dashboard-seed",
            SourceType = "Seed",
            ImportedAt = DateTime.UtcNow,
            TotalRecords = reports.Count,
            Status = "Completed",
            Message = "Seeded sample country-level COVID-19 dashboard data."
        });

        await context.SaveChangesAsync();
    }

    private static IEnumerable<CovidDailyReport> CreateReports(int countryId, CountrySeed seed)
    {
        var factors = new[] { 0.982m, 0.993m, 1m };
        var previousConfirmed = 0;

        for (var i = 0; i < factors.Length; i++)
        {
            var confirmed = (int)Math.Round(seed.Confirmed * factors[i], MidpointRounding.AwayFromZero);
            var deaths = (int)Math.Round(confirmed * seed.FatalityRate / 100m, MidpointRounding.AwayFromZero);
            var recovered = (int)Math.Round(confirmed * seed.RecoveryRate / 100m, MidpointRounding.AwayFromZero);

            if (deaths + recovered > confirmed)
            {
                recovered = confirmed - deaths;
            }

            var now = DateTime.UtcNow;

            yield return new CovidDailyReport
            {
                CountryId = countryId,
                ReportDate = LatestReportDate.AddDays(i - 2),
                Confirmed = confirmed,
                Deaths = deaths,
                Recovered = recovered,
                Active = confirmed - deaths - recovered,
                DailyIncrease = i == 0 ? confirmed / 200 : confirmed - previousConfirmed,
                CaseFatalityRate = confirmed == 0 ? 0 : Math.Round((decimal)deaths / confirmed * 100m, 4),
                RecoveryRate = confirmed == 0 ? 0 : Math.Round((decimal)recovered / confirmed * 100m, 4),
                CreatedAt = now,
                UpdatedAt = now
            };

            previousConfirmed = confirmed;
        }
    }

    private static IReadOnlyList<CountrySeed> GetCountrySeeds() =>
    [
        new("US", "US", "USA", 37.0902m, -95.7129m, "Americas", 52280854, 1.56m, 78.5m),
        new("India", "IN", "IND", 20.5937m, 78.9629m, "Asia", 34793333, 1.38m, 97.7m),
        new("Brazil", "BR", "BRA", -14.2350m, -51.9253m, "Americas", 22243266, 2.78m, 96.0m),
        new("United Kingdom", "GB", "GBR", 55.3781m, -3.4360m, "Europe", 11958928, 1.24m, 82.0m),
        new("Russia", "RU", "RUS", 61.5240m, 105.3188m, "Europe", 10213265, 2.96m, 87.5m),
        new("France", "FR", "FRA", 46.2276m, 2.2137m, "Europe", 9220540, 1.35m, 78.0m),
        new("Germany", "DE", "DEU", 51.1657m, 10.4515m, "Europe", 7009648, 1.58m, 84.0m),
        new("Turkey", "TR", "TUR", 38.9637m, 35.2433m, "Asia", 9309094, 0.88m, 93.5m),
        new("Spain", "ES", "ESP", 40.4637m, -3.7492m, "Europe", 5718007, 1.56m, 86.5m),
        new("Italy", "IT", "ITA", 41.8719m, 12.5674m, "Europe", 5647313, 2.43m, 82.5m),
        new("Argentina", "AR", "ARG", -38.4161m, -63.6167m, "Americas", 5460042, 2.15m, 91.0m),
        new("Colombia", "CO", "COL", 4.5709m, -74.2973m, "Americas", 5129281, 2.53m, 95.0m),
        new("Iran", "IR", "IRN", 32.4279m, 53.6880m, "Asia", 6191612, 2.13m, 92.5m),
        new("Indonesia", "ID", "IDN", -0.7893m, 113.9213m, "Asia", 4261677, 3.38m, 95.5m),
        new("Poland", "PL", "POL", 51.9194m, 19.1451m, "Europe", 4079762, 2.33m, 86.0m),
        new("Mexico", "MX", "MEX", 23.6345m, -102.5528m, "Americas", 3951339, 7.54m, 82.0m),
        new("Ukraine", "UA", "UKR", 48.3794m, 31.1656m, "Europe", 3659924, 2.62m, 88.0m),
        new("South Africa", "ZA", "ZAF", -30.5595m, 22.9375m, "Africa", 3417029, 2.64m, 90.5m),
        new("Netherlands", "NL", "NLD", 52.1326m, 5.2913m, "Europe", 3097020, 0.68m, 82.0m),
        new("Philippines", "PH", "PHL", 12.8797m, 121.7740m, "Asia", 2838592, 1.81m, 97.0m),
        new("Malaysia", "MY", "MYS", 4.2105m, 101.9758m, "Asia", 2738976, 1.15m, 96.4m),
        new("Vietnam", "VN", "VNM", 14.0583m, 108.2772m, "Asia", 1651673, 1.90m, 72.5m),
        new("Canada", "CA", "CAN", 56.1304m, -106.3468m, "Americas", 2059808, 1.47m, 86.0m),
        new("Japan", "JP", "JPN", 36.2048m, 138.2529m, "Asia", 1730665, 1.06m, 98.0m),
        new("Thailand", "TH", "THA", 15.8700m, 100.9925m, "Asia", 2217319, 0.98m, 96.0m)
    ];

    private sealed record CountrySeed(
        string Name,
        string Iso2,
        string Iso3,
        decimal Lat,
        decimal Long,
        string Region,
        int Confirmed,
        decimal FatalityRate,
        decimal RecoveryRate);
}
