using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Wander.Shared.Models;

namespace Wander.Server.Controllers
{
    [ApiController]
    [Route("api/trailnames")]
    public class TrailNamesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TrailNamesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("names")]
        public async Task<ActionResult<IEnumerable<Way>>> GetTrailNames()
        {
            var trailNames = await _context.Ways
                .FromSqlRaw("SELECT DISTINCT TrailName FROM Trails WHERE TrailName IS NOT NULL ORDER BY TrailName")
                .ToListAsync();

            return Ok(trailNames);
        }

    }

}
