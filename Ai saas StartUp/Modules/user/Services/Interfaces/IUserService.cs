using Ai_saas_StartUp.Common.Dtos.Responses;
using Ai_saas_StartUp.Modules.user.Dtos.Response;

namespace Ai_saas_StartUp.Modules.user.Services.Interfaces
{
    public interface IUserService
    {
        public Task<ApiResponse<UserInfo>> GetCurrentUser(int UserID);
        public Task<ApiResponse<List<UsersAllForSearch>>> GetAllUsers();
        public Task<ApiResponse<List<UsersAllForSearch>>> SearchUser(string SearchKeyWord);
    }
}
