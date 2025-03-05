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

namespace Wander.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly QueryService _queryService;
        Random rand = new Random();

        //******************************************************************************
        public UserController(ApplicationDbContext context)
        {
            _queryService = new QueryService(context);
            _context = context;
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
            var userByName = await _context.Users.FromSqlRaw(
                    "SELECT * " +
                    "FROM users AS u " +
                    "WHERE username='" + name + "';"
                ).ToListAsync();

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
            var userByName = await _context.Users.FromSqlRaw(
                    "SELECT * " +
                    "FROM Users AS u " +
                    "WHERE u.Username='" + name + "';"
                ).ToListAsync();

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

            userByName = await _context.Users.FromSqlRaw(
                "INSERT INTO Users (username, password, salt) " +
                "VALUES('" + name 
                        + "', '" 
                        + hashedPassword 
                        + "', '" 
                        + salt 
                        + "'); " +
                "SELECT * " +
                    "FROM users AS u " +
                    "WHERE u.Username='" + name + "';"
                ).ToListAsync();

            if (!userByName.Any())
                return Ok(-2);

            return Ok(userByName[0].UserID);
        }

        [HttpGet("verifyUser")]
        public async Task<ActionResult<bool>> VerifyUser(string name, string password)
        {
            var userByName = await _queryService.RunSelectUserByNameAsync(name);
            string hashedProvidedPassword = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(password + userByName[0].Salt)));
            var verify = await _queryService.RunVerification(name, hashedProvidedPassword);
            if (userByName.Any())
            {
                return true;
            }
            return false;
        }
    }
}
