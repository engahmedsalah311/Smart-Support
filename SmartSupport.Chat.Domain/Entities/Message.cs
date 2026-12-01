namespace SmartSupport.Chat.Domain.Entities
{
    public class Message
    {
        public Guid Id { get; set; }

        public Guid ConversationId { get; set; }

        public Guid TenantId { get; set; }

        public MessageRole Role { get; set; }

        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// JSON-serialized list of document sources used to ground an assistant answer.
        /// </summary>
        public string? SourcesJson { get; set; }

        public string? LlmProvider { get; set; }

        public long? InputTokens { get; set; }

        public long? OutputTokens { get; set; }

        public DateTime CreatedAtUtc { get; set; }

        public Conversation Conversation { get; set; } = null!;
    }

    public enum MessageRole
    {
        User = 1,
        Assistant = 2
    }
}
