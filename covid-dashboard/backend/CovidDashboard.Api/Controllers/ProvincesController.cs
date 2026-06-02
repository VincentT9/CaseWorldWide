using CovidDashboard.Api.Data;
using CovidDashboard.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Results;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;

namespace CovidDashboard.Api.Controllers;

public class ProvincesController : ODataController
{
    private readonly CovidDbContext _context;

    public ProvincesController(CovidDbContext context)
    {
        _context = context;
    }

    [EnableQuery]
    public IActionResult Get()
    {
        return Ok(_context.Provinces.AsNoTracking());
    }

    [EnableQuery]
    public SingleResult<Province> Get([FromRoute] int key)
    {
        return SingleResult.Create(_context.Provinces.AsNoTracking().Where(x => x.ProvinceId == key));
    }
}
