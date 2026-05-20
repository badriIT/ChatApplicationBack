using System.Text.Json.Serialization;

namespace Ai_saas_StartUp.Common.Extinsions
{
    public static class EnumSerialize
    {
        public static IServiceCollection AddEmumSerialize(this IServiceCollection services)
        {

            services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.Converters
                        .Add(new JsonStringEnumConverter());
                });
            return services;
        }
    }
}
