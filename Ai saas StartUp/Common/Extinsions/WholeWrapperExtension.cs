using Ai_saas_StartUp.Modules.Auth;
using Ai_saas_StartUp.Modules.Chat.Services.Implementations;
using Ai_saas_StartUp.Modules.Chat.Services.Interfaces;
using Ai_saas_StartUp.Modules.Helpers;
using Ai_saas_StartUp.Modules.user.Services.Implementations;
using Ai_saas_StartUp.Modules.user.Services.Interfaces;

namespace Ai_saas_StartUp.Common.Extinsions
{
    public static class WholeWrapperExtension
    {
        public static IServiceCollection AddWholeWrapper(this IServiceCollection services)
        {
            services.SignalIr();
            services.Cors();
            services.AddFluentValidator();
            services.AddAppSwagger();
            services.AddAuthModule();
            services.AddEmumSerialize();
            services.AddScoped<IUserIdProvider, UserIdProvider>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IChatService, ChatService>();
           
            return services;
        }
    }
}
