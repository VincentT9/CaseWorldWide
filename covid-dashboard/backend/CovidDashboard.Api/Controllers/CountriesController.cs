using CovidDashboard.Api.Data;
using CovidDashboard.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Results;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;

namespace CovidDashboard.Api.Controllers;

public class CountriesController : ODataController
{
    private readonly CovidDbContext _context;

    public CountriesController(CovidDbContext context)
    {
        _context = context;
    }

    [EnableQuery]
    public IActionResult Get()
    {
        return Ok(_context.Countries.AsNoTracking());
    }

    [EnableQuery]
    public SingleResult<Country> Get([FromRoute] int key)
    {
        return SingleResult.Create(_context.Countries.AsNoTracking().Where(x => x.CountryId == key));
    }
}
