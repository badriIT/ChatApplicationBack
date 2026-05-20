using Ai_saas_StartUp.Common.Dtos.Responses;
using Ai_saas_StartUp.Models;
using Ai_saas_StartUp.Modules.user.Dtos.Response;

namespace Ai_saas_StartUp.Modules.Chat.Services.Interfaces
{
    public interface IChatService
    {
        public Task<ApiResponse<MessageWrap>> FoundMessageHistory(int ReceiverId, int SenderId);

        public Task<ApiResponse<List<UsersAllForSearch>>> DisplayAllUsersChatWith(int CurrentUserId);
    }
}
