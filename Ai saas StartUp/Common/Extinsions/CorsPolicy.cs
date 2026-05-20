namespace Ai_saas_StartUp.Common.Extinsions
{
    public static class CorsPolicy
    {
        public static IServiceCollection Cors(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", builder =>
                {
                    builder.WithOrigins("http://localhost:4200") // exact frontend
                           .AllowAnyMethod()
                           .AllowAnyHeader()
                           .AllowCredentials(); // REQUIRED for SignalR
                });
            });
            return services;
        }
    }
} 