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
        private readonly QueryController _queryService;

        //******************************************************************************
        public TrailSegmentController(ApplicationDbContext context)
        {
            _queryService = new QueryController(context);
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
        [HttpGet("customPlot")]
        public async Task<ActionResult<IEnumerable<TrailSegment>>> GetPlotTrails(int plotId)
        {
            var ways = await _queryService.GetPlotSegmentsAsync(plotId);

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
            await _queryService.PostNewPlot(request);

            return CreatedAtAction("GetWay", new { id = request.way[0].SegmentID }, request.way);
        }

        [HttpGet("user")]
        public async Task<IActionResult> GetUserTrails([FromQuery] int userid)
        {
            var trails = await _queryService.GetUserTrails(userid);

            return Ok(trails);
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Trail>>> SearchTrails(
            [FromQuery] string? name,
            [FromQuery] double? minLen,
            [FromQuery] double? maxLen,
            [FromQuery] double? distance,
            [FromQuery] double? lat,
            [FromQuery] double? lng,
            [FromQuery] double? height)
        {
            var results = await _queryService.SearchTrailsAsync(name ?? "", minLen, maxLen, distance, lat, lng, height);
            Console.WriteLine("Got {0} trails from search", results.Count);
            return Ok(results);
        }


        [HttpPost("edit")]
        public async Task<ActionResult> EditTrail([FromQuery] int trailid, [FromBody] TrailRequest request)
        {
            await _queryService.EditTrail(trailid, request);

            return CreatedAtAction("EditTrail", new { id = request.way[0].SegmentID });
        }
    }
}