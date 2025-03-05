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
    public class TrailSegmentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        //******************************************************************************
        public TrailSegmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        //******************************************************************************
        // GET: api/Ways
        // Retrieves a list of all ways from the database.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TrailSegment>>> GetWays()
        {
            var ways = await _context.TrailSegments.FromSqlRaw(
                "SELECT p.TrailID, p.SegmentID, p.Terrain, p.Distance, ST_AsGeoJSON(ST_Transform(p.SegmentPath,4326)) as SegmentPath " +
                "FROM planet_osm_line as p;"
                ).ToListAsync();

            return Ok(ways);
        }

        //******************************************************************************
        // GET: api/WaysBounded
        // Retrieves a list of all ways from the database.
        [HttpGet("bounded")]
        public async Task<ActionResult<IEnumerable<TrailSegment>>> GetWaysBounded(
            string sw_lng, 
            string sw_lat, 
            string ne_lng, 
            string ne_lat)
        {
            var ways = await _context.TrailSegments.FromSqlRaw(
                "SELECT p.TrailID, p.SegmentID, p.Terrain, p.Distance, ST_AsGeoJSON(ST_Transform(p.SegmentPath, 4326)) AS SegmentPath " +
                "FROM TrailSegments AS p " +
                "WHERE p.SegmentPath && ST_Transform(" +
                "    ST_MakeEnvelope(" +
                sw_lng + ", " +
                sw_lat + ", " +
                ne_lng + ", " +
                ne_lat + ", " +
                "4326), 3857" +
                ");"
                ).ToListAsync();

            return Ok(ways);
        }

        //******************************************************************************
        // GET: api/WaysCrossing
        // Retrieves a list of all ways intersecting a given way from the database.
        [HttpGet("crossing")]
        public async Task<ActionResult<IEnumerable<TrailSegment>>> GetWaysCrossing(string wayId)
        {
            var ways = await _context.TrailSegments.FromSqlRaw(
                "SELECT p.TrailID, p.SegmentID, p.Terrain, p.Distance, ST_AsGeoJSON(ST_Transform(p.SegmentPath, 4326)) AS SegmentPath " +
                "FROM TrailSegments AS p " +
                "WHERE ST_Crosses(" +
                    "ST_Transform(p.SegmentPath, 4326), " +
                    "ST_Transform(" +
                        "(SELECT p.SegmentPath " +
                            "FROM TrailSegments AS p " +
                            "WHERE p.SegmentID=" + wayId + "), " +
                        "4326" +
                    ")" +
                ");"
                ).ToListAsync();

            return Ok(ways);
        }

        //******************************************************************************
        // GET: api/Ways/5
        // Retrieves a specific way by its ID. Returns 404 if the way is not found.
        [HttpGet("{id}")]
        public async Task<ActionResult<TrailSegment>> GetWay(int id)
        {
            var user = await _context.TrailSegments.FindAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            return user;
        }

        //******************************************************************************
        // PUT: api/Ways/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        // Updates an existing way. Returns 400 if the ID does not match and 404 if the way is not found.
        [HttpPut("{id}")]
        public async Task<IActionResult> PutWay(int id, TrailSegment way)
        {
            if (id != way.TrailID)
            {
                return BadRequest();
            }

            _context.Entry(way).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!WayExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        //******************************************************************************
        // POST: api/Ways
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        // Adds a new way to the database and returns the created way with its ID.
        [HttpPost]
        public async Task<ActionResult<User>> PostWay(TrailSegment way)
        {
            _context.TrailSegments.Add(way);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetWay", new { id = way.SegmentID }, way);
        }

        //******************************************************************************
        // DELETE: api/Ways/5
        // Deletes a way by its ID. Returns 404 if the way is not found.
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWay(int id)
        {
            var way = await _context.TrailSegments.FindAsync(id);
            if (way == null)
            {
                return NotFound();
            }

            _context.TrailSegments.Remove(way);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        //******************************************************************************
        //Checks if way exists, without return.
        //Useful in the case of adding ways to databases
        private bool WayExists(int id)
        {
            return _context.TrailSegments.Any(e => e.SegmentID == id);
        }

        //******************************************************************************
        // GET: api/TrailSegment/filter
        // Retrieves trails filtered by Terrain type and Distance range
        [HttpGet("filter")]
        public async Task<ActionResult<IEnumerable<TrailSegment>>> GetFilteredTrails(
            [FromQuery] string? terrain,
            [FromQuery] double? minDistance,
            [FromQuery] double? maxDistance)
        {
            var query = _context.TrailSegments.AsQueryable();

            // Filter by terrain if specified
            if (!string.IsNullOrEmpty(terrain))
            {
                query = query.Where(s => s.Terrain == terrain);
            }

            // Filter by minimum distance
            if (minDistance.HasValue)
            {
                query = query.Where(s => s.Distance >= minDistance.Value);
            }

            // Filter by maximum distance
            if (maxDistance.HasValue)
            {
                query = query.Where(s => s.Distance <= maxDistance.Value);
            }

            var filteredSegments = await query.ToListAsync();
            return Ok(filteredSegments);
        }

    }
}