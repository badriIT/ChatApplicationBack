using System.Text;
using Ai_saas_StartUp.Common.Services.Implementations;
using Ai_saas_StartUp.Common.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace Ai_saas_StartUp.Common.Extinsions
{
    public static class JwtExtension
    {
        public static IServiceCollection AddAppAuthentication(
       this IServiceCollection services,
       IConfiguration config)
        {
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        ValidIssuer = "chven",
                        ValidAudience = "isini",

                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(
                                "Blakhljkqrtojh134iotuoiewjytijdkljgaejktioqwejrwuokyhqoriejtoiwqtosdfsdfsdfsdfsdfsdfC"
                            )
                        ),

                        ClockSkew = TimeSpan.Zero
                    };
                });

            services.AddScoped<IJwtService, JwtService>();

            return services;
        }
    }
}
