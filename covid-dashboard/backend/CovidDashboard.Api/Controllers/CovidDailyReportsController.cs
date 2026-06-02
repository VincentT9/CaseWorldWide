using CovidDashboard.Api.Data;
using CovidDashboard.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Results;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;

namespace CovidDashboard.Api.Controllers;

public class CovidDailyReportsController : ODataController
{
    private readonly CovidDbContext _context;

    public CovidDailyReportsController(CovidDbContext context)
    {
        _context = context;
    }

    [EnableQuery]
    public IActionResult Get()
    {
        return Ok(_context.CovidDailyReports.AsNoTracking());
    }

    [EnableQuery]
    public SingleResult<CovidDailyReport> Get([FromRoute] int key)
    {
        return SingleResult.Create(_context.CovidDailyReports.AsNoTracking().Where(x => x.ReportId == key));
    }
}
