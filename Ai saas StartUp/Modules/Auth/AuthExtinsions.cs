using Ai_saas_StartUp.Modules.Auth.Services.Implementations;
using Ai_saas_StartUp.Modules.Auth.Services.Interfaces;

namespace Ai_saas_StartUp.Modules.Auth
{
    public static class AuthExtinsions
    {
        public static IServiceCollection AddAuthModule(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthSerivce>();
            return services;
        }
    }
}
