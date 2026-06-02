using CovidDashboard.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CovidDashboard.Api.Data;

public class CovidDbContext : DbContext
{
    public CovidDbContext(DbContextOptions<CovidDbContext> options)
        : base(options)
    {
    }

    public DbSet<Country> Countries => Set<Country>();
    public DbSet<Province> Provinces => Set<Province>();
    public DbSet<CovidDailyReport> CovidDailyReports => Set<CovidDailyReport>();
    public DbSet<DataImportLog> DataImportLogs => Set<DataImportLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Country>()
            .HasKey(x => x.CountryId);

        modelBuilder.Entity<Country>()
            .Property(x => x.CountryName)
            .HasMaxLength(120)
            .IsRequired();

        modelBuilder.Entity<Country>()
            .Property(x => x.Lat)
            .HasPrecision(10, 6);

        modelBuilder.Entity<Country>()
            .Property(x => x.Long)
            .HasPrecision(10, 6);

        modelBuilder.Entity<Province>()
            .HasKey(x => x.ProvinceId);

        modelBuilder.Entity<Province>()
            .Property(x => x.ProvinceName)
            .HasMaxLength(160)
            .IsRequired();

        modelBuilder.Entity<Province>()
            .Property(x => x.Lat)
            .HasPrecision(10, 6);

        modelBuilder.Entity<Province>()
            .Property(x => x.Long)
            .HasPrecision(10, 6);

        modelBuilder.Entity<CovidDailyReport>()
            .HasKey(x => x.ReportId);

        modelBuilder.Entity<CovidDailyReport>()
            .Property(x => x.CaseFatalityRate)
            .HasPrecision(8, 4);

        modelBuilder.Entity<CovidDailyReport>()
            .Property(x => x.RecoveryRate)
            .HasPrecision(8, 4);

        modelBuilder.Entity<DataImportLog>()
            .HasKey(x => x.DataImportLogId);

        modelBuilder.Entity<Province>()
            .HasOne(x => x.Country)
            .WithMany(x => x.Provinces)
            .HasForeignKey(x => x.CountryId);

        modelBuilder.Entity<CovidDailyReport>()
            .HasOne(x => x.Country)
            .WithMany(x => x.CovidDailyReports)
            .HasForeignKey(x => x.CountryId);

        modelBuilder.Entity<CovidDailyReport>()
            .HasOne(x => x.Province)
            .WithMany(x => x.CovidDailyReports)
            .HasForeignKey(x => x.ProvinceId);

        modelBuilder.Entity<CovidDailyReport>()
            .HasIndex(x => new { x.CountryId, x.ReportDate });

        modelBuilder.Entity<CovidDailyReport>()
            .HasIndex(x => x.ReportDate);
    }
}
