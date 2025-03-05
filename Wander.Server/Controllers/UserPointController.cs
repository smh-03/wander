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
        private readonly QueryService _queryService;

        //******************************************************************************
        public UserPointController(ApplicationDbContext context)
        {
            _queryService = new QueryService(context);
            _context = context;
        }

        //******************************************************************************
        // GET: api/Points
        // Retrieves a list of all points from the database.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserPoint>>> GetPoints()
        {
            var points = await _queryService.RunSelectQueryAsync<UserPoint>(
                    $"SELECT p.UserID, p.PointID, ST_AsGeoJSON(ST_Transform(p.Waypoint, 4326)) as Waypoint, p.PointName FROM UserPoints as p;");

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
            await _queryService.RunNonSelectQueryAsync(
                $"INSERT INTO UserPoints (UserID, Waypoint, PointName) VALUES ({newPoint.UserID}, ST_SetSRID(ST_GeomFromGeoJSON({newPoint.Waypoint}), 4326), {newPoint.PointName})");
            return CreatedAtAction("GetPoint", new { id = newPoint.PointID }, newPoint);
        }
    }
}