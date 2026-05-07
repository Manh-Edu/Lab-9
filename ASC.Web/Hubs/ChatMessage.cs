namespace ASC.Web.Hubs
{
    public class ChatMessage
    {
        public string RoomId { get; set; } = string.Empty;
        public string SenderEmail { get; set; } = string.Empty;
        public string SenderRole { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime SentOn { get; set; } = DateTime.UtcNow;
    }
}
