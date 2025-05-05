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
        public async Task<ActionResult<User>> grabUserWithToken(int user, string token)
        {
            var userByID = await _queryService.RunSelectUserByIDAsync(user);

            if (!userByID.Any())
            {
                User failUser = new User();
                failUser.UserID = -2;

                return Ok(failUser);
            }

            // Sanitize before passing
            User userReturn = userByID[0];
            userReturn.Password = "";
            userReturn.Salt = "";

            return Ok(userReturn);
        }
    }
}