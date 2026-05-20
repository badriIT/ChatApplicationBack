using Ai_saas_StartUp.Common.Dtos.Responses;
using Ai_saas_StartUp.Core;
using Ai_saas_StartUp.Modules.Auth.dtos.Request;
using Ai_saas_StartUp.Modules.Auth.Dtos.Request;

namespace Ai_saas_StartUp.Modules.Auth.Services.Interfaces
{
    public interface IAuthService
    {
        public Task<ApiResponse<string>> Register(RegisterDto registerDto);
        public Task<ApiResponse<object>> Login(LoginDto loginDto);
    }
}
