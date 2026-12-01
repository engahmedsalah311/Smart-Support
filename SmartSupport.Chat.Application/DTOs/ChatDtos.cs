using System.ComponentModel.DataAnnotations;

namespace SmartSupport.Chat.Application.DTOs
{
    public sealed class CreateConversationRequest
    {
        [MaxLength(200)]
        public string? Title { get; set; }
    }

    public sealed class SendMessageRequest
    {
        [Required, MaxLength(4000)]
        public string Content { get; set; } = string.Empty;
    }

    public sealed class ConversationDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAtUtc { get; set; }
        public DateTime UpdatedAtUtc { get; set; }
    }

    public sealed class ConversationDetailsDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAtUtc { get; set; }
        public DateTime UpdatedAtUtc { get; set; }
        public IReadOnlyList<MessageDto> Messages { get; set; } = [];
    }

    public sealed class MessageDto
    {
        public Guid Id { get; set; }
        public string Role { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public IReadOnlyList<ChatSourceDto> Sources { get; set; } = [];
        public DateTime CreatedAtUtc { get; set; }
    }

    public sealed class ChatSourceDto
    {
        public Guid DocumentId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public int PageNumber { get; set; }
        public int ChunkIndex { get; set; }
        public float Score { get; set; }
    }

    public sealed class ChatMetricsDto
    {
        public double? TotalDurationMs { get; set; }
        public long? InputTokens { get; set; }
        public long? OutputTokens { get; set; }
        public long? TotalTokens { get; set; }
        public long? CachedInputTokens { get; set; }
        public long? ReasoningTokens { get; set; }
        public double? TokensPerSecond { get; set; }
    }

    public sealed class SendMessageResponse
    {
        public Guid ConversationId { get; set; }
        public MessageDto UserMessage { get; set; } = null!;
        public MessageDto AssistantMessage { get; set; } = null!;
        public ChatMetricsDto Metrics { get; set; } = new();
    }
}
