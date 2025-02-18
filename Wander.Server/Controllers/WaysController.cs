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
    public class WaysController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        //******************************************************************************
        public WaysController(ApplicationDbContext context)
        {
            _context = context;
        }

        //******************************************************************************
        // GET: api/Ways
        // Retrieves a list of all ways from the database.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Way>>> GetWays()
        {
            var ways = await _context.Ways.FromSqlRaw(
                "SELECT p.osm_id, ST_AsGeoJSON(ST_Transform(p.way,4326)) as way" +
                //"p.name, p.surface " +
                "FROM planet_osm_line as p " +
                "LIMIT 100;"
                ).ToListAsync();

            return Ok(ways);
        }

        //******************************************************************************
        // GET: api/WaysBounded
        // Retrieves a list of all ways from the database.
        [HttpGet("bounded")]
        public async Task<ActionResult<IEnumerable<Way>>> GetWaysBounded(
            string sw_lng, 
            string sw_lat, 
            string ne_lng, 
            string ne_lat)
        {
            var ways = await _context.Ways.FromSqlRaw(
                "SELECT p.osm_id, ST_AsGeoJSON(ST_Transform(p.way, 4326)) AS way " +
                //"p.name, p.surface" +
                "FROM planet_osm_line AS p " +
                "WHERE p.way && ST_Transform(" +
                "    ST_MakeEnvelope(" +
                sw_lng + ", " +
                sw_lat + ", " +
                ne_lng + ", " +
                ne_lat + ", " +
                "4326), 3857" +
                ");"
                //"LIMIT 100;"
                ).ToListAsync();

            return Ok(ways);
        }

        //******************************************************************************
        // GET: api/WaysCrossing
        // Retrieves a list of all ways intersecting a given way from the database.
        [HttpGet("crossing")]
        public async Task<ActionResult<IEnumerable<Way>>> GetWaysCrossing(string wayId)
        {
            var ways = await _context.Ways.FromSqlRaw(
                "SELECT p.osm_id, ST_AsGeoJSON(ST_Transform(p.way, 4326)) AS way " +
                //"p.name, p.surface" +
                "FROM planet_osm_line AS p " +
                "WHERE ST_Crosses(" +
                    "ST_Transform(p.way, 4326), " +
                    "ST_Transform(" +
                        "(SELECT p.way " +
                            "FROM planet_osm_line AS p " +
                            "WHERE p.osm_id=" + wayId + "), " +
                        "4326" +
                    ")" +
                ") " +
                "LIMIT 100;"
                ).ToListAsync();

            return Ok(ways);
        }

        //******************************************************************************
        // GET: api/Ways/5
        // Retrieves a specific way by its ID. Returns 404 if the way is not found.
        [HttpGet("{id}")]
        public async Task<ActionResult<Way>> GetWay(int id)
        {
            var user = await _context.Ways.FindAsync(id);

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
        public async Task<IActionResult> PutWay(int id, Way way)
        {
            if (id != way._id)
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
        public async Task<ActionResult<User>> PostWay(Way way)
        {
            _context.Ways.Add(way);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetWay", new { id = way._id }, way);
        }

        //******************************************************************************
        // DELETE: api/Ways/5
        // Deletes a way by its ID. Returns 404 if the way is not found.
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWay(int id)
        {
            var way = await _context.Ways.FindAsync(id);
            if (way == null)
            {
                return NotFound();
            }

            _context.Ways.Remove(way);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        //******************************************************************************
        //Checks if way exists, without return.
        //Useful in the case of adding ways to databases
        private bool WayExists(int id)
        {
            return _context.Ways.Any(e => e._id == id);
        }
    }
}