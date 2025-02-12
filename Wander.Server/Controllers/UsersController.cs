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
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        Random rand = new Random();

        //******************************************************************************
        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        //******************************************************************************
        // GET: api/USers
        // Attempts to log in a given user
        // Returns -1 if user is not found
        // Returns -2 if the password is incorrect
        // Returns user id otherwise
        [HttpGet("logInUser")]
        public async Task<ActionResult<int>> LogInUser()
        {
            //var userByName = await _context.Users.FromSql(
            //    FormattableStringFactory.Create(
            //    "SELECT *" +
            //        "FROM users AS u" +
            //        "WHERE username=" + user._name
            //    )).ToListAsync();

            //if (!userByName.Any())
            //    return Ok(-1);

            //string hashedProvidedPassword = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(user._password + userByName[0]._salt)));

            //if(hashedProvidedPassword == userByName[0]._password)
            //    return Ok(-2);


            //return Ok(userByName[0]._id);
            return Ok(0);
        }

        //******************************************************************************
        // POST: api/RegisterUser
        // Puts a new user into the database
        // Returns -1 if the username is taken
        [HttpPost("registerUser")]
        public async Task<ActionResult<int>> RegisterUser()
        {
            //var userWithSameUsername = await _context.Ways.FromSql(
            //    FormattableStringFactory.Create(
            //        "SELECT *" +
            //        "FROM users AS u" +
            //        "WHERE username=" + user._name
            //    )).ToListAsync();

            //if(userWithSameUsername.Any())
            //    return Ok(-1);

            //// Generate a salt of random size
            //int stringlen = rand.Next(4, 10);
            //int randValue;
            //string salt = "";
            //char letter;
            //for (int i = 0; i < stringlen; i++)
            //{

            //    // Generating a random number. 
            //    randValue = rand.Next(0, 26);

            //    // Generating random character by converting 
            //    // the random number into character. 
            //    letter = Convert.ToChar(randValue + 65);

            //    // Appending the letter to string. 
            //    salt = salt + letter;
            //}

            //string hashedPassword = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(user._password + salt)));

            //await _context.Ways.FromSql(
            //    FormattableStringFactory.Create(
            //        "INSERT INTO users" +
            //        "VALUES(" +
            //            "nextval('iditerator'), "
            //            + user._name + ", " +
            //            hashedPassword + ", " +
            //            salt +
            //        ");"
            //    )).ToListAsync();

            return Ok(0);
        }
    }
}
