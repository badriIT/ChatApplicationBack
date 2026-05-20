using Ai_saas_StartUp.Data;
using Ai_saas_StartUp.Enums;
using Ai_saas_StartUp.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ai_saas_StartUp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly DataContext _context;

        public UserController(DataContext context)
        {
            _context = context;
        }

        [HttpPost("add-user")]
        public async Task<IActionResult> AddUser( string name, string email, string password)
        {
            var user = new User
            {
                Name = name,
                Email = email,
                Password = password
            };

            _context.user.Add(user);
            await _context.SaveChangesAsync(); // Save first so EF assigns user.Id

            // Now user.Id is set by the database — safe to use as FK
            var profile = new UserProfile
            {
                UserId = user.Id,
                Name = name,
                Email = email
            };

            _context.userProfiles.Add(profile);
            await _context.SaveChangesAsync();

            return Ok(user);
        }


        
        //[HttpGet("get-all-users")]
        //public async Task<IActionResult> GetAllUser()
        //{
        //    var users = await _context.userProfiles.ToListAsync();

        //    return Ok(users);
        //}

       
    }
}