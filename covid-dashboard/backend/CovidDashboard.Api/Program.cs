using CovidDashboard.Api.Data;
using CovidDashboard.Api.Models;
using Microsoft.AspNetCore.OData;
using Microsoft.EntityFrameworkCore;
using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:5000");

builder.Services.AddDbContext<CovidDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services
    .AddControllers()
    .AddOData(options =>
    {
        options.Select()
            .Filter()
            .OrderBy()
            .Expand()
            .Count()
            .SetMaxTop(1000)
            .AddRouteComponents("odata", GetEdmModel());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("AllowAll");
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CovidDbContext>();

    try
    {
        db.Database.Migrate();
        DbSeeder.SeedAsync(db).GetAwaiter().GetResult();
    }
    catch (Exception ex)
    {
        app.Logger.LogWarning(ex, "Database migration or seed failed. Check the PostgreSQL connection string.");
    }
}

app.Run();

static IEdmModel GetEdmModel()
{
    var builder = new ODataConventionModelBuilder();

    builder.EntitySet<Country>("Countries").EntityType.HasKey(x => x.CountryId);
    builder.EntitySet<Province>("Provinces").EntityType.HasKey(x => x.ProvinceId);
    builder.EntitySet<CovidDailyReport>("CovidDailyReports").EntityType.HasKey(x => x.ReportId);

    return builder.GetEdmModel();
}
