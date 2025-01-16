using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wander.Shared.Models;

namespace Wander.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WaysController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public WaysController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Ways
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Way>>> GetWays()
        {
            var ways = await _context.Ways.FromSqlRaw("SELECT p.osm_id, ST_AsGeoJSON(ST_Transform(p.way,4326)) as way FROM planet_osm_line as p WHERE p.name is null;").ToListAsync();

            return Ok(ways);
        }

        // GET: api/Ways/5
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

        // PUT: api/Ways/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutWay(int id, Way way)
        {
            if (id != way.Id)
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

        // POST: api/Ways
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<User>> PostWay(Way way)
        {
            _context.Ways.Add(way);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetWay", new { id = way.Id }, way);
        }

        // DELETE: api/Ways/5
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

        private bool WayExists(int id)
        {
            return _context.Ways.Any(e => e.Id == id);
        }
    }
}
