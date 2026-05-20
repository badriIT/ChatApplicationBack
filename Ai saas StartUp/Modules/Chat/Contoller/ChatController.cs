using System.Security.Claims;
using Ai_saas_StartUp.Enums;
using Ai_saas_StartUp.Modules.Chat.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ai_saas_StartUp.Modules.Chat.Contoller
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;

        public ChatController(IChatService chatService)
        {
            _chatService = chatService;

        }

        private int GetCurrentUserIdFromClaims() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));



        [HttpGet("Get-Chat-History/{ReceiverId}/{SenderId}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = EnumAccessCompiler.User)]

        public async Task<IActionResult> GetCHatHistory(int ReceiverId, int SenderId)
        {
            var result =  await _chatService.FoundMessageHistory(ReceiverId, SenderId);
            return StatusCode(result.Status, result);

        }

        [HttpGet("Get-Users-Chat-With")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = EnumAccessCompiler.User)]

        public async Task<IActionResult> GetUsersChatWith()
        {
            var result = await _chatService.DisplayAllUsersChatWith(GetCurrentUserIdFromClaims());
            return StatusCode(result.Status, result);
        }

    }
}
