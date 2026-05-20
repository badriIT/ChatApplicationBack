namespace Ai_saas_StartUp.Common.Extinsions
{
    public static class SignaIR
    {
        public static IServiceCollection SignalIr(this IServiceCollection services)
        {
            services.AddSignalR();
            
            return services;
        }
    }
}
