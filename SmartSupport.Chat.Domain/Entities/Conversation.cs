namespace SmartSupport.Chat.Domain.Entities
{
    public class Conversation
    {
        public Guid Id { get; set; }

        public Guid TenantId { get; set; }

        public Guid UserId { get; set; }

        public string Title { get; set; } = string.Empty;

        public ConversationStatus Status { get; set; } = ConversationStatus.Active;

        public DateTime CreatedAtUtc { get; set; }

        public DateTime UpdatedAtUtc { get; set; }

        public ICollection<Message> Messages { get; set; } = new List<Message>();
    }

    public enum ConversationStatus
    {
        Active = 1,
        Archived = 2
    }
}
