using Microsoft.AspNetCore.SignalR;

namespace Ai_saas_StartUp.Modules.Helpers
{
    public class UserIdProvider : IUserIdProvider
    {
        public string? GetUserId(HubConnectionContext connection)
        {
            return connection.GetHttpContext()?.Request.Query["userId"];
        }
    }
}
