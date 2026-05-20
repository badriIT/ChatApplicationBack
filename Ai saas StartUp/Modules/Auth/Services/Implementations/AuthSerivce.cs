using Ai_saas_StartUp.Common.Dtos.Responses;
using Ai_saas_StartUp.Common.Services.Implementations;
using Ai_saas_StartUp.Common.Services.Interfaces;
using Ai_saas_StartUp.Core;
using Ai_saas_StartUp.Data;
using Ai_saas_StartUp.Models;
using Ai_saas_StartUp.Modules.Auth.dtos.Request;
using Ai_saas_StartUp.Modules.Auth.Dtos.Request;
using Ai_saas_StartUp.Modules.Auth.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ai_saas_StartUp.Modules.Auth.Services.Implementations
{
    public class AuthSerivce : IAuthService
    {
        private readonly DataContext _db;
        private readonly IJwtService _jwtService;

        public AuthSerivce(DataContext db, IJwtService jwtService)
        {
            _db = db;
            _jwtService = jwtService;
        }
        public async Task<ApiResponse<string>> Register(RegisterDto registerDto)
        {
            if (await _db.user.AnyAsync(U => U.Email == registerDto.Email))
            {
                return ApiResponse<string>.AlreadyExist(default, "Email already exists");
            }


            var HashPassword = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);

            var NewUser = new User
            {
                Name = registerDto.Name,
                Email = registerDto.Email,
                Password = HashPassword
            };

            _db.user.Add(NewUser);
            await _db.SaveChangesAsync();

            var UserProfile = new UserProfile
            {
                UserId = NewUser.Id,
                Email = NewUser.Email,
                Name = NewUser.Name,
                ConnectionId = ""

            };

            _db.userProfiles.Add(UserProfile);
            await _db.SaveChangesAsync();

            return  ApiResponse<string>.Created(default, "User created successfully");



           
        }

        public async Task<ApiResponse<object>> Login(LoginDto loginDto)
        {
            var user = await _db.user
                .Include(u => u.UserProfile)
                .FirstOrDefaultAsync(u => u.Email == loginDto.Email);

            if (user == null)
                return ApiResponse<object>.NotFound("User not found");

            if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, user.Password))
                return ApiResponse<object>.Unauthorized("Invalid Credentials");

            var token = _jwtService.GenerateUserToken(user.UserProfile);

            return ApiResponse<object>.Success(token);
        }

        
    }
}
