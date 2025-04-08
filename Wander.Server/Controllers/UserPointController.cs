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
        private readonly QueryController _queryService;

        //******************************************************************************
        public UserPointController(ApplicationDbContext context)
        {
            _queryService = new QueryController(context);
        }

        //******************************************************************************
        // GET: api/Points
        // Retrieves a list of all points from the database.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserPoint>>> GetPoints()
        {
            var points = await _queryService.GetUserPointAsync();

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
            await _queryService.AddUserPointAsync(newPoint);
            return CreatedAtAction("GetPoint", new { id = newPoint.PointID }, newPoint);
        }
    }
}