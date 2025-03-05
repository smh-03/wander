using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Wander.Shared.Models;
using static Wander.Client.Pages.MapPage;

namespace Wander.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TrailSegmentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly QueryService _queryService;

        //******************************************************************************
        public TrailSegmentController(ApplicationDbContext context)
        {
            _queryService = new QueryService(context);
        }

        //******************************************************************************
        // GET: api/Ways
        // Retrieves a list of all ways from the database.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TrailSegment>>> GetWays()
        {
            var ways = await _queryService.GetTrailSegmentAsync();

            return Ok(ways);
        }

        //******************************************************************************
        // GET: api/WaysBounded
        // Retrieves a list of all ways from the database.
        [HttpGet("bounded")]
        public async Task<ActionResult<IEnumerable<TrailSegment>>> GetWaysBounded(
            double sw_lng,
            double sw_lat,
            double ne_lng,
            double ne_lat)
        {
            var ways = await _queryService.GetTrailSegmentsBoundedAsync(sw_lng, sw_lat, ne_lng, ne_lat);

            return Ok(ways);
        }

        //******************************************************************************
        // GET: api/WaysCrossing
        // Retrieves a list of all ways intersecting a given way from the database.
        [HttpGet("crossing")]
        public async Task<ActionResult<IEnumerable<TrailSegment>>> GetWaysCrossing(string wayId)
        {
            var ways = await _queryService.GetCrossingTrailSegmentsAsync(wayId);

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

        [HttpPost]
        public async Task<ActionResult<User>> PostNewTrail([FromBody] TrailRequest request)
        {
            // Insert trail and get its ID
            var trailid = await _context.Trails
                .FromSqlRaw(@"INSERT INTO Trails (TrailName, TrailLength) 
                      VALUES ({0}, {1}) RETURNING TrailID;",
                              request.trail.TrailName, request.way.Distance)
                .Select(t => t.TrailID)
                .FirstOrDefaultAsync();

            if (trailid == 0) return BadRequest("Failed to create trail");

            // Insert into UserTrails
            await _context.Database.ExecuteSqlRawAsync(@"
        INSERT INTO UserTrails (UserID, TrailID)
        VALUES ({0}, {1});",
                request.user.UserID, trailid
            );

            // Insert into TrailSegments
            await _context.Database.ExecuteSqlRawAsync(@"
        INSERT INTO TrailSegments (TrailID, Terrain, Distance, SegmentPath)
        VALUES ({0}, '{1}', ST_Length(ST_Transform(ST_GeomFromGeoJSON({2}), 4326)), 
        ST_SetSRID(ST_GeomFromGeoJSON({2}), 4326));",
                trailid, request.way.Terrain, request.way.SegmentPath
            );

            return CreatedAtAction("GetWay", new { id = request.way.SegmentID }, request.way);
        }

    }
}