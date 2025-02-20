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

        public TrailController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("names")]
        public async Task<IActionResult> GetTrailNames()
        {
            var trailNames = await _context.Database.SqlQueryRaw<string>("SELECT TrailName FROM Trails ORDER BY TrailID").ToListAsync();

            return Ok(trailNames);
        }

    }

}
