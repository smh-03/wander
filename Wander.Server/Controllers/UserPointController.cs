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

#nullable disable

namespace Wander.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserPointController : Controller
    {
        private readonly ApplicationDbContext _context;

        //******************************************************************************
        public UserPointController(ApplicationDbContext context)
        {
            _context = context;
        }

        //******************************************************************************
        // GET: api/Points
        // Retrieves a list of all points from the database.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserPoint>>> GetPoints()
        {
            var points = await _context.UserPoints.FromSqlRaw("SELECT p.UserID, p.PointID, ST_AsGeoJSON(ST_Transform(p.Waypoint, 4326)) as Waypoint, p.PointName FROM UserPoints as p;").ToListAsync();

            return Ok(points);
        }

        //******************************************************************************
        // Gets point from the database.
        [HttpGet("{id}")]
        public async Task<ActionResult<UserPoint>> GetPoint(int id)
        {
            var pt = await _context.UserPoints.FindAsync(id);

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
            await _context.Database.ExecuteSqlRawAsync(
                "INSERT INTO UserPoints (UserID, Waypoint, PointName) " +
                "VALUES ({0}, ST_SetSRID(ST_GeomFromGeoJSON({1}), 4326), {2})",
                newPoint.UserID, newPoint.Waypoint, newPoint.PointName);

            return CreatedAtAction("GetPoint", new { id = newPoint.PointID }, newPoint);
        }
    }
}