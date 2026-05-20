using Ai_saas_StartUp.Common.Dtos.Responses;
using Ai_saas_StartUp.Data;
using Ai_saas_StartUp.Modules.user.Dtos.Response;
using Ai_saas_StartUp.Modules.user.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ai_saas_StartUp.Modules.user.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly DataContext _db;

        public UserService(DataContext db)
        {
            _db = db;
        }

        public async Task<ApiResponse<UserInfo>> GetCurrentUser(int UserID)
        {
            var FoundedUser = await _db.userProfiles.FirstOrDefaultAsync(u => u.UserId == UserID);

            if (FoundedUser == null)
            {
                return ApiResponse<UserInfo>.NotFound("User Not Found");
            }

            var UserInfo = new UserInfo
            {
                Id = FoundedUser.Id,
                Email = FoundedUser.Email,
                Name = FoundedUser.Name,
                Role = FoundedUser.Role,
                ConnectionId = FoundedUser.ConnectionId
            };

            return ApiResponse<UserInfo>.Founded(UserInfo);
        }

        public async Task<ApiResponse<List<UsersAllForSearch>>> GetAllUsers()
        {
            var Users = await _db.userProfiles.Select(u => new UsersAllForSearch
            {
                Id = u.Id,
                Email = u.Email,
                Name = u.Name,
                Role = u.Role
            }).ToListAsync();

            if (Users == null || Users.Count == 0)
            {
                return ApiResponse<List<UsersAllForSearch>>.NotFound("No Users Found");
            }

            return ApiResponse<List<UsersAllForSearch>>.Founded(Users);
        }

        public async Task<ApiResponse<List<UsersAllForSearch>>> SearchUser(string SearchKeyWord)
        {
            var User = await _db.userProfiles.Where(u => u.Name.ToLower().Contains(SearchKeyWord))
                .Select(u => new UsersAllForSearch
                {
                    Id = u.Id,
                    Email = u.Email,
                    Name = u.Name,
                    Role = u.Role
                }).ToListAsync();
            if (User == null || User.Count == 0)
            {
                return ApiResponse<List<UsersAllForSearch>>.NotFound("No User Found");
            }
            return ApiResponse<List<UsersAllForSearch>>.Founded(User);
        }
    }
}
