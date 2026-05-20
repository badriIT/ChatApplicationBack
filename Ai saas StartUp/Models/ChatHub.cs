using Microsoft.AspNetCore.SignalR;
using Ai_saas_StartUp.Models;
using Ai_saas_StartUp.Data;

namespace Ai_saas_StartUp.Hubs
{
    public class ChatHub : Hub
    {
        private readonly DataContext _context;
        private static Dictionary<string, int> _connections = new();

        public ChatHub(DataContext context)
        {
            _context = context;
        }

        public override async Task OnConnectedAsync()
        {
            var userIdString = Context.GetHttpContext().Request.Query["userId"];
            if (int.TryParse(userIdString, out int userId))
            {
                _connections[Context.ConnectionId] = userId;
                var user = _context.userProfiles.FirstOrDefault(x => x.Id == userId);
                if (user != null)
                {
                    user.ConnectionId = Context.ConnectionId;
                    await _context.SaveChangesAsync();
                    Console.WriteLine($"CONNECTED: {user.Name} -> {Context.ConnectionId}");
                }
            }
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            _connections.Remove(Context.ConnectionId);
            await base.OnDisconnectedAsync(exception);
        }

        public async Task SendMessage(int receiverUserId, string message)
        {
            try
            {
                if (!_connections.TryGetValue(Context.ConnectionId, out int senderUserId))
                {
                    await Clients.Caller.SendAsync("ErrorMessage", "Not authenticated");
                    return;
                }

                Console.WriteLine($"senderUserId: {senderUserId}, receiverUserId: {receiverUserId}");

                var receiverConnectionId = _connections.FirstOrDefault(x => x.Value == receiverUserId).Key;

              
                if (!string.IsNullOrEmpty(receiverConnectionId))
                    await Clients.Client(receiverConnectionId).SendAsync("ReceiveMessage", senderUserId, message);

               
                await Clients.Caller.SendAsync("ReceiveMessage", senderUserId, message);

                
                var messageWrap = _context.MessageWrap.FirstOrDefault(x =>
                    (x.WhoSentId == senderUserId && x.WhoGetId == receiverUserId) ||
                    (x.WhoSentId == receiverUserId && x.WhoGetId == senderUserId));

                if (messageWrap == null)
                {
                    messageWrap = new MessageWrap
                    {
                        WhoSentId = senderUserId,
                        WhoGetId = receiverUserId,
                        Messages = new List<Message>()
                    };
                    _context.MessageWrap.Add(messageWrap);
                    await _context.SaveChangesAsync();
                }

                _context.Messages.Add(new Message
                {
                    MessageWrapId = messageWrap.Id,
                    ReceiverUserId = receiverUserId,
                    SenderUserId = senderUserId,
                    Text = message
                });
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"FULL ERROR: {ex.Message}");
                Console.WriteLine($"INNER: {ex.InnerException?.Message}");
            }
        }
    }
}