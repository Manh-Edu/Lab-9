using ASC.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace ASC.Web.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly IServiceRequestOperations _serviceRequests;
        private readonly IChatMessageStore _store;

        public ChatHub(IServiceRequestOperations serviceRequests, IChatMessageStore store)
        {
            _serviceRequests = serviceRequests;
            _store = store;
        }

        public async Task JoinRoom(string partitionKey, string rowKey)
        {
            var (roomId, allowed) = await AuthorizeAsync(partitionKey, rowKey);
            if (!allowed)
            {
                throw new HubException("Not authorized for this chat room.");
            }

            await Groups.AddToGroupAsync(Context.ConnectionId, roomId);

            var history = _store.GetByRoom(roomId);
            await Clients.Caller.SendAsync("ReceiveHistory", history);

            var (email, role) = ResolveSender();
            await Clients.Group(roomId).SendAsync("UserJoined", new { email, role, sentOn = DateTime.UtcNow });
        }

        public async Task LeaveRoom(string partitionKey, string rowKey)
        {
            var roomId = BuildRoomId(partitionKey, rowKey);
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomId);
        }

        public async Task SendMessage(string partitionKey, string rowKey, string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            var (roomId, allowed) = await AuthorizeAsync(partitionKey, rowKey);
            if (!allowed)
            {
                throw new HubException("Not authorized to send to this room.");
            }

            var (email, role) = ResolveSender();
            var chat = new ChatMessage
            {
                RoomId = roomId,
                SenderEmail = email,
                SenderRole = role,
                Message = message.Trim(),
                SentOn = DateTime.UtcNow
            };

            _store.Add(chat);
            await Clients.Group(roomId).SendAsync("ReceiveMessage", chat);
        }

        private async Task<(string roomId, bool allowed)> AuthorizeAsync(string partitionKey, string rowKey)
        {
            var roomId = BuildRoomId(partitionKey, rowKey);
            var sr = await _serviceRequests.GetServiceRequestAsync(partitionKey, rowKey);
            if (sr == null)
            {
                return (roomId, false);
            }

            var user = Context.User;
            if (user == null) return (roomId, false);

            if (user.IsInRole("Admin"))
            {
                return (roomId, true);
            }

            var email = user.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value
                        ?? user.Identity?.Name
                        ?? string.Empty;

            if (user.IsInRole("Engineer") &&
                string.Equals(sr.ServiceEngineer, email, StringComparison.OrdinalIgnoreCase))
            {
                return (roomId, true);
            }

            if (string.Equals(sr.PartitionKey, email, StringComparison.OrdinalIgnoreCase))
            {
                return (roomId, true);
            }

            return (roomId, false);
        }

        private (string email, string role) ResolveSender()
        {
            var user = Context.User;
            var email = user?.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value
                        ?? user?.Identity?.Name
                        ?? "unknown";
            var role = user?.IsInRole("Admin") == true ? "Admin"
                     : user?.IsInRole("Engineer") == true ? "Engineer"
                     : "User";
            return (email, role);
        }

        private static string BuildRoomId(string partitionKey, string rowKey) => $"{partitionKey}|{rowKey}";
    }
}
