using System.Security.Claims;
using Ai_saas_StartUp.Enums;
using Ai_saas_StartUp.Modules.user.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ai_saas_StartUp.Modules.user.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        private int GetCurrentUserIdFromClaims() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));



        [HttpGet("get-current-user")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = EnumAccessCompiler.User)]
        public async Task<IActionResult> GetCurrentUser()
        {

            var result = await _userService.GetCurrentUser(GetCurrentUserIdFromClaims());
            return StatusCode(result.Status, result);

        }

        [HttpGet("get-all-users")]
        public async Task<IActionResult> GetAllUsersForSearch()
        {
            var result = await _userService.GetAllUsers();
            return StatusCode(result.Status, result);
        }

        [HttpGet("search-user/{SearchKeyWord}")]

        public async Task<IActionResult> SearchUser(string SearchKeyWord)
        {
            var result = await _userService.SearchUser(SearchKeyWord);
            return StatusCode(result.Status, result);
        }


        
    }
}
