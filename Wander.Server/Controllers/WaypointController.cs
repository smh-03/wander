using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.IO;
using Npgsql;
using Wander.Shared.Models;
using NetTopologySuite.Geometries;

namespace Wander.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WaypointsController : Controller
    {
        private readonly ApplicationDbContext _context;

        //******************************************************************************
        public WaypointsController(ApplicationDbContext context)
        {
            _context = context;
        }

        //******************************************************************************
        // GET: api/Points
        // Retrieves a list of all points from the database.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserPoint>>> GetPoints()
        {
            var points = await _context.Points.FromSqlRaw("SELECT p.point_id, p.point_way FROM temp_points as p LIMIT 10;").ToListAsync();

            return Ok(points);
        }

        //******************************************************************************
        // Gets point from the database.
        [HttpGet("{id}")]
        public async Task<ActionResult<UserPoint>> GetPoint(int id)
        {
            var pt = await _context.Points.FindAsync(id);

            if (pt == null)
            {
                return NotFound();
            }

            return pt;
        }

        //******************************************************************************
        // Adds a point to the database.
        [HttpPost]
        public async Task<ActionResult<UserPoint>> PostPoint(UserPoint newPoint)
        {
            _context.Points.Add(newPoint);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPoint", new { id = newPoint._id }, newPoint);
        }
    }
}