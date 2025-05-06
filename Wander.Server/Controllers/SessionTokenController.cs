using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wander.Shared.Models;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Diagnostics.Metrics;

namespace Wander.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SessionTokenController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly QueryController _queryService;
        Random rand = new Random();

        //******************************************************************************
        public SessionTokenController(ApplicationDbContext context)
        {
            _context = context;
            _queryService = new QueryController(context);
        }

        //******************************************************************************
        // GET: api/createSession
        // Attempts to create a session token
        // Returns "" on failure
        // Returns session token otherwise
        [HttpGet("createSession")]
        public async Task<ActionResult<string>> CreateSession(int user)
        {
            string token;
            List<SessionToken> uniquetoken;
            do
            {
                // Generate a token of random size
                int stringlen = rand.Next(20, 26);
                int randValue;
                token = "\"";
                char letter;
                for (int i = 0; i < stringlen; i++)
                {

                    // Generating a random number. 
                    randValue = rand.Next(0, 26);

                    // Generating random character by converting 
                    // the random number into character. 
                    letter = Convert.ToChar(randValue + 65);

                    // Appending the letter to string. 
                    token = token + letter;
                }
                uniquetoken = await _queryService.CheckTokenUnique(token + "\"");
            }
            while (uniquetoken.Any());

            token = token + "\"";
            int rowsAffected = await _queryService.RunNonSelectQueryAsync(
                $"INSERT INTO SessionTokens (userid, token) VALUES ({user}, {token});");

            if (rowsAffected == 0)
                return Ok("");


            return Ok(token);
        }

        //******************************************************************************
        // GET: api/validateSession
        // Validates session token
        // Returns -1 on failure
        // Returns the id otherwise
        [HttpGet("validateSession")]
        public async Task<ActionResult<bool>> ValidateSession(int user, string token)
        {
            var userid = await _queryService.ValidateSession(user, token);

            return Ok(userid.Any() ? true : false);
        }

        //******************************************************************************
        // GET: api/deleteSession
        // Deletes session token
        // Returns -1 on failure
        // Returns 0 otherwise
        [HttpGet("deleteSession")]
        public async Task<ActionResult<int>> DeleteSession(string token)
        {
            int rowsAffected = await _queryService.RunNonSelectQueryAsync(
                $"DELETE FROM SessionTokens WHERE token ILIKE {'%' + token + '%'};");

            return Ok(rowsAffected > 0 ? 0 : -1);
        }
    }
}