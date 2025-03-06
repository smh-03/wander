using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Wander.Shared.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Wander.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TrailController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly QueryService _queryService;

        public TrailController(ApplicationDbContext context)
        {
            _queryService = new QueryService(context);
        }

        [HttpGet("names")]
        public async Task<IActionResult> GetTrailNames()
        {
            var trails = await _context.Database.SqlQueryRaw<object>(
                @"SELECT TrailID, TrailName, ST_X(ST_Centroid(ST_Transform(way, 4326))) AS Longitude,
                ST_Y(ST_Centroid(ST_Transform(way, 4326))) AS Latitude
                FROM Trails").ToListAsync();

            return Ok(trails);
        }
    }
}