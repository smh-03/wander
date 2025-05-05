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

namespace Wander.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly QueryController _queryService;
        Random rand = new Random();

        //******************************************************************************
        public UserController(ApplicationDbContext context)
        {
            _context = context;
            _queryService = new QueryController(context);
        }

        //******************************************************************************
        // GET: api/logInUser
        // Attempts to log in a given user
        // Returns -1 if user is not found
        // Returns -2 if the password is incorrect
        // Returns user id otherwise
        [HttpGet("logInUser")]
        public async Task<ActionResult<int>> LogInUser(string name, string password)
        {
            var userByName = await _queryService.RunSelectUserByNameAsync(name);

            if (!userByName.Any())
                return Ok(-1);

            string hashedProvidedPassword = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(password + userByName[0].Salt)));

            if (hashedProvidedPassword != userByName[0].Password)
                return Ok(-2);


            return Ok(userByName[0].UserID);
        }

        //******************************************************************************
        // GET: api/userSignUp
        // Puts a new user into the database
        // Returns -1 if the username is taken
        // Returns -2 if the registration fails
        // Returns the id otherwise
        [HttpGet("userSignUp")]
        public async Task<ActionResult<int>> UserSignUp(string name, string password)
        {
            var userByName = await _queryService.RunSelectUserByNameAsync(name);

            if (userByName.Any())
                return Ok(-1);

            // Generate a salt of random size
            int stringlen = rand.Next(4, 10);
            int randValue;
            string salt = "";
            char letter;
            for (int i = 0; i < stringlen; i++)
            {

                // Generating a random number. 
                randValue = rand.Next(0, 26);

                // Generating random character by converting 
                // the random number into character. 
                letter = Convert.ToChar(randValue + 65);

                // Appending the letter to string. 
                salt = salt + letter;
            }

            string hashedPassword = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(password + salt)));

            await _queryService.RunNonSelectQueryAsync(
                $"INSERT INTO Users (username, password, salt) VALUES ({name}, {hashedPassword}, {salt});");

            userByName = await _queryService.RunSelectUserByNameAsync(name);

            if (!userByName.Any())
                return Ok(-2);

            return Ok(userByName[0].UserID);
        }

        [HttpGet("arbitraryTask")]
        public async Task<ActionResult<int>> ArbitraryTask(string name)
        {
            var user = await _queryService.RunSelectUserByNameAsync(name);
            if (user.Any())
            {
                return 0;
            }
            return -2;
        }

        [HttpGet("grabUserWithToken")]
        public async Task<ActionResult<User>> grabUserWithToken(SessionToken sessionToken)
        {
            var userByID = await _queryService.RunSelectUserByIDAsync(sessionToken.UserID);

            if (!userByID.Any())
            {
                User user = new User();
                user.UserID = -2;

                return Ok(user);
            }

            // Sanitize before passing
            User userReturn = userByID[0];
            userReturn.Password = "";
            userReturn.Salt = "";

            return Ok(userReturn);
        }
    }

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
                token = "";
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
                uniquetoken = await _queryService.CheckTokenUnique(token);
            }
            while (uniquetoken.Any());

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
        public async Task<ActionResult<bool>> ValidateSession(SessionToken sessionToken)
        {
            var userid = await _queryService.ValidateSession(sessionToken);

            return Ok(userid.Any() ? true : false);
        }

        //******************************************************************************
        // GET: api/deleteSession
        // Deletes session token
        // Returns -1 on failure
        // Returns 0 otherwise
        [HttpGet("deleteSession")]
        public async Task<ActionResult<int>> DeleteSession(SessionToken sessionToken)
        {
            int rowsAffected = await _queryService.RunNonSelectQueryAsync(
                $"DELETE FROM SessionTokens WHERE sessiontoken = {sessionToken.Token});");

            return Ok(rowsAffected > 0 ? 0 : -1);
        }
    }
}