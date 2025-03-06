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
        public async Task<ActionResult<List<Trail>>> GetTrailNames()
        {
            var trails = await _context.Database.SqlQueryRaw<Trail>("SELECT * FROM Trails;").ToListAsync();

            return Ok(trails);
        }

        [HttpGet("{trailId}")]
        public async Task<ActionResult<List<TrailSegment>>> GetTrailData(int trailid)
        {
            var trails = await _context.Database.SqlQueryRaw<TrailSegment>($"SELECT * FROM TrailSegments WHERE TrailID = {trailid}").ToListAsync();

            return Ok(trails);
        }
    }
}