namespace ASC.Web.Hubs
{
    public interface IChatMessageStore
    {
        void Add(ChatMessage message);
        IReadOnlyList<ChatMessage> GetByRoom(string roomId);
    }
}
