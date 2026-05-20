using Ai_saas_StartUp.Modules.Auth.dtos.Request;
using Ai_saas_StartUp.Modules.Auth.Dtos.Request;
using Ai_saas_StartUp.Modules.Auth.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ai_saas_StartUp.Modules.Auth.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            var res = await _authService.Register(registerDto);
            return StatusCode(res.Status, res);
        }

        [HttpPost("login")]

        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            var res = await _authService.Login(loginDto);
            return StatusCode(res.Status, res);
        }
    }
}
