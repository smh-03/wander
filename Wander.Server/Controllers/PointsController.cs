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
    [Route("api/[controller]")]
    [ApiController]
    public class PointsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PointsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Points
        // Retrieves a list of all points from the database.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<point>>> GetPoints()
        {
            var points = await _context.Points.FromSqlRaw("SELECT p.point_id, ST_AsGeoJSON(ST_Transform(p.point_way,4326)) as point_way FROM temp_points as p LIMIT 10;").ToListAsync();

            return Ok(points);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<point>> GetPoint(int id)
        {
            var pt = await _context.Points.FindAsync(id);

            if (pt == null)
            {
                return NotFound();
            }

            return pt;
        }
        [HttpPost]
        public async Task<ActionResult<point>> PostPoint(point newPoint)
        {
            _context.Points.Add(newPoint);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPoint", new { id = newPoint._Id }, newPoint);
        }
    }
}
