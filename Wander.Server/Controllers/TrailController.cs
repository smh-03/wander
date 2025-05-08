using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Azure.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Wander.Shared.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static Wander.Client.Pages.MapPage;

namespace Wander.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TrailController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly QueryController _queryService;

        public TrailController(ApplicationDbContext context)
        {
            _queryService = new QueryController(context);
            _context = context;
        }

        [HttpGet("names")]
        public async Task<IActionResult> GetTrailNames()
        {
            var trails = await _queryService.GetTrailsAsync();

            return Ok(trails);
        }

        [HttpGet("name")]
        public async Task<IActionResult> GetTrailName(int userid, int trailid)
        {
            var trailname = await _queryService.GetTrailName(userid, trailid);

            return Ok(trailname);
        }

        [HttpPost("rename")]
        public async Task<IActionResult> RenameTrail([FromQuery] int trailid, [FromQuery]string name)
        {
            await _queryService.RenameTrail(trailid,  name);

            return CreatedAtAction("RenameTrail", new { id = trailid });
        }

        [HttpPost("delete")]
        public async Task<IActionResult> DeleteTrail([FromQuery] int trailid, [FromQuery] int userid)
        {
            await _queryService.DeleteTrail(trailid, userid);

            return CreatedAtAction("DeleteTrail", new { id = trailid });
        }

        [HttpGet("{trailid}")]
        public async Task<Trail> GetTrail(int trailid)
        {
            return await _queryService.GetTrail(trailid);
        }

        [HttpPost("getNames")]
        public async Task<ActionResult<Dictionary<int, string?>>> GetTrailNames([FromBody] List<int> trailIds)
        {
            Console.WriteLine("GOT HERE");
            var trailNames = await _queryService.GetTrailNamesFromIds(trailIds);
            return Ok(trailNames);
        }
    }
}