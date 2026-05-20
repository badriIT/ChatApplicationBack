using Ai_saas_StartUp.Core;
using Ai_saas_StartUp.Models;

namespace Ai_saas_StartUp.Common.Services.Interfaces
{
    public interface IJwtService
    {
        UserToken GenerateUserToken(UserProfile userProfile);
    }
}
