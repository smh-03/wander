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
using static Wander.Client.Pages.MapPage;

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
            _context = context;
        }

        [HttpGet("names")]
        public async Task<IActionResult> GetTrailNames()
        {
            var trails = _context.Trails.FromSqlRaw("SELECT * FROM Trails;").ToListAsync();

            return Ok(trails);
        }

        [HttpGet("{trailid}")]
        public async Task<IActionResult> GetTrailLocations(int trailid)
        {
            var result = await _context.Database.SqlQueryRaw<(double latitude, double longitude)>(
                        $"SELECT ST_X(SegmentPath) AS X, ST_Y(SegmentPath) AS Y FROM TrailSegments WHERE TrailID = {trailid}").ToListAsync();

            return Ok(result);
        }
    }
}