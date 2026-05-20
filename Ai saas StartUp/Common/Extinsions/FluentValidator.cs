using System.Reflection;
using FluentValidation;
using FluentValidation.AspNetCore;

namespace Ai_saas_StartUp.Common.Extinsions
{
    public static class FluentValidator
    {
        public static IServiceCollection AddFluentValidator(this IServiceCollection services)
        {
            services.AddFluentValidationAutoValidation();
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            return services;
        }
    }
}
