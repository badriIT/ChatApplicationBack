using Ai_saas_StartUp.Common.Dtos.Responses;
using Ai_saas_StartUp.Data;
using Ai_saas_StartUp.Models;
using Ai_saas_StartUp.Modules.Chat.Services.Interfaces;
using Ai_saas_StartUp.Modules.user.Dtos.Response;
using Microsoft.EntityFrameworkCore;

namespace Ai_saas_StartUp.Modules.Chat.Services.Implementations
{
    public class ChatService : IChatService
    {

        private readonly DataContext _db;

        public ChatService(DataContext db)
        {
            _db = db;
        }
        public async Task<ApiResponse<MessageWrap>> FoundMessageHistory(int ReceiverId, int SenderId)
        {
            var foundedChatHistory =  await _db.MessageWrap
            .Include(x => x.Messages.OrderBy(m => m.SentAt))
            .FirstOrDefaultAsync(u =>
             (u.WhoGetId == ReceiverId && u.WhoSentId == SenderId) ||
             (u.WhoSentId == ReceiverId && u.WhoGetId == SenderId));

            if (foundedChatHistory == null)
                return ApiResponse<MessageWrap>.NotFound("No chat history found");

            return ApiResponse<MessageWrap>.Founded(foundedChatHistory);
        }

        public async Task<ApiResponse<List<UsersAllForSearch>>> DisplayAllUsersChatWith(int UserId)
        {
            var myChats = await _db.MessageWrap.Where(x => x.WhoSentId == UserId || x.WhoGetId == UserId).ToListAsync();

            if(myChats.Count == 0)
            {
                return ApiResponse<List<UsersAllForSearch>>.NotFound("chats not found");
            }

            var otherUserIds = myChats.Select(x => x.WhoSentId == UserId ? x.WhoGetId : x.WhoSentId).ToList();


            var chatUsers = await _db.userProfiles.Where(u => otherUserIds.Contains(u.Id)).Select(u => new UsersAllForSearch
            {
                Email = u.Email,
                Id = u.Id,
                Name = u.Name,
                Role = u.Role,
            }) .ToListAsync();

            return ApiResponse<List<UsersAllForSearch>>.Founded(chatUsers);
        }
    }
}

