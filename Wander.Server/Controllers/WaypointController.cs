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
        public async Task<ActionResult<IEnumerable<Waypoint>>> GetPoints()
        {
            var points = await _context.Ways.FromSqlRaw(
                "SELECT p.point_id, ST_AsGeoJSON(ST_Transform(p.point_way,4326)) " +
                "FROM temp_points as p " +
                "LIMIT 100;"
                ).ToListAsync();

            return Ok(points);
        }

        //******************************************************************************
        [HttpGet("{id}")]
        public async Task<ActionResult<Waypoint>> GetPoint(int id)
        {
            var pt = await _context.Points.FindAsync(id);

            if (pt == null)
            {
                return NotFound();
            }

            return pt;
        }

        //******************************************************************************
        [HttpPost]
        public async Task<ActionResult<Waypoint>> PostPoint(Waypoint newPoint)
        {            
            await _context.Database.ExecuteSqlRawAsync($@"
            INSERT INTO temp_points (point_way) 
            VALUES (ST_SetSRID(ST_GeomFromGeoJSON('{newPoint._point}'), 4326))
            ");

            return CreatedAtAction("GetPoint", new { id = newPoint._id }, newPoint);
        }
    }
}