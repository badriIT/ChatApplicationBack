using Microsoft.AspNetCore.SignalR;

namespace Ai_saas_StartUp.Modules.Helpers
{
    public interface IUserIdProvider
    {
        string? GetUserId(HubConnectionContext connection);
    }
}
