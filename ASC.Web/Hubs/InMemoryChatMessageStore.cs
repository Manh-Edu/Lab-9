using System.Collections.Concurrent;

namespace ASC.Web.Hubs
{
    public class InMemoryChatMessageStore : IChatMessageStore
    {
        private readonly ConcurrentDictionary<string, List<ChatMessage>> _rooms = new();

        public void Add(ChatMessage message)
        {
            var list = _rooms.GetOrAdd(message.RoomId, _ => new List<ChatMessage>());
            lock (list)
            {
                list.Add(message);
            }
        }

        public IReadOnlyList<ChatMessage> GetByRoom(string roomId)
        {
            if (!_rooms.TryGetValue(roomId, out var list))
            {
                return Array.Empty<ChatMessage>();
            }
            lock (list)
            {
                return list.ToList();
            }
        }
    }
}
