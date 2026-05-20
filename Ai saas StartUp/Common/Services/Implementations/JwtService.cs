using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Ai_saas_StartUp.Common.Services.Interfaces;
using Ai_saas_StartUp.Core;
using Ai_saas_StartUp.Models;
using Microsoft.IdentityModel.Tokens;

namespace Ai_saas_StartUp.Common.Services.Implementations
{
    public class JwtService : IJwtService
    {
        public UserToken GenerateUserToken(UserProfile user)
        {
            var jwtKey = "Blakhljkqrtojh134iotuoiewjytijdkljgaejktioqwejrwuokyhqoriejtoiwqtosdfsdfsdfsdfsdfsdfC";
            var jwtIssuer = "chven";
            var jwtAudience = "isini";
            var jwtDuration = 300;


            var secuirityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(secuirityKey, SecurityAlgorithms.HmacSha256);


            var Claims = new[]
           {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString())
           };

            var token = new JwtSecurityToken(

                issuer: jwtIssuer,
                audience: jwtAudience,
                expires: DateTime.Now.AddMinutes(jwtDuration),
                claims: Claims,
                signingCredentials: credentials
            );

            return new UserToken
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token)
            };
        }
    }
}
