using SmartSupport.BuildingBlocks.MultiTenancy;
using SmartSupport.BuildingBlocks.Results;
using SmartSupport.Chat.Application.DTOs;
using SmartSupport.Chat.Application.Errors;
using SmartSupport.Chat.Application.Interfaces;
using SmartSupport.Chat.Domain.Entities;
using System.Text.Json;

namespace SmartSupport.Chat.Application.Services
{
    /// <summary>
    /// Conversations are private to their owner: every access is filtered by the current
    /// TenantId AND UserId. Tenant admins do not gain access to other users' conversations.
    /// </summary>
    public sealed class ChatService : IChatService
    {
        private const int MaxMessageLength = 4000;
        private const int MaxTitleLength = 200;
        private const string DefaultTitle = "New conversation";

        private readonly IConversationRepository _conversations;
        private readonly IRagAnswerService _ragAnswerService;
        private readonly ICurrentTenant _currentTenant;

        public ChatService(
            IConversationRepository conversations,
            IRagAnswerService ragAnswerService,
            ICurrentTenant currentTenant)
        {
            _conversations = conversations;
            _ragAnswerService = ragAnswerService;
            _currentTenant = currentTenant;
        }

        public async Task<Result<ConversationDto>> CreateConversationAsync(
            CreateConversationRequest request,
            CancellationToken cancellationToken = default)
        {
            if (!_currentTenant.IsAuthenticated)
                return ChatErrors.Unauthenticated;

            var now = DateTime.UtcNow;

            var conversation = new Conversation
            {
                Id = Guid.NewGuid(),
                TenantId = _currentTenant.TenantId,
                UserId = _currentTenant.UserId,
                Title = NormalizeTitle(request.Title) ?? DefaultTitle,
                Status = ConversationStatus.Active,
                CreatedAtUtc = now,
                UpdatedAtUtc = now
            };

            await _conversations.AddAsync(conversation, cancellationToken);
            await _conversations.SaveChangesAsync(cancellationToken);

            return MapConversation(conversation);
        }

        public async Task<Result<IReadOnlyList<ConversationDto>>> ListConversationsAsync(
            CancellationToken cancellationToken = default)
        {
            if (!_currentTenant.IsAuthenticated)
                return ChatErrors.Unauthenticated;

            var conversations = await _conversations.ListOwnedAsync(
                _currentTenant.TenantId,
                _currentTenant.UserId,
                cancellationToken);

            IReadOnlyList<ConversationDto> result = conversations.Select(MapConversation).ToList();
            return Result.Success(result);
        }

        public async Task<Result<ConversationDetailsDto>> GetConversationAsync(
            Guid conversationId,
            CancellationToken cancellationToken = default)
        {
            if (!_currentTenant.IsAuthenticated)
                return ChatErrors.Unauthenticated;

            var conversation = await _conversations.GetOwnedAsync(
                conversationId,
                _currentTenant.TenantId,
                _currentTenant.UserId,
                includeMessages: true,
                cancellationToken);

            if (conversation is null)
                return ChatErrors.ConversationNotFound;

            return new ConversationDetailsDto
            {
                Id = conversation.Id,
                Title = conversation.Title,
                Status = conversation.Status.ToString(),
                CreatedAtUtc = conversation.CreatedAtUtc,
                UpdatedAtUtc = conversation.UpdatedAtUtc,
                Messages = conversation.Messages
                    .OrderBy(x => x.CreatedAtUtc)
                    .ThenBy(x => x.Role)
                    .Select(MapMessage)
                    .ToList()
            };
        }

        public async Task<Result<SendMessageResponse>> SendMessageAsync(
            Guid conversationId,
            SendMessageRequest request,
            CancellationToken cancellationToken = default)
        {
            if (!_currentTenant.IsAuthenticated)
                return ChatErrors.Unauthenticated;

            var content = request.Content?.Trim();

            if (string.IsNullOrWhiteSpace(content))
                return ChatErrors.EmptyMessage;

            if (content.Length > MaxMessageLength)
                return ChatErrors.MessageTooLong;

            var tenantId = _currentTenant.TenantId;

            var conversation = await _conversations.GetOwnedAsync(
                conversationId,
                tenantId,
                _currentTenant.UserId,
                includeMessages: false,
                cancellationToken);

            if (conversation is null)
                return ChatErrors.ConversationNotFound;

            if (conversation.Status != ConversationStatus.Active)
                return ChatErrors.ConversationArchived;

            var userMessage = new Message
            {
                Id = Guid.NewGuid(),
                ConversationId = conversation.Id,
                TenantId = tenantId,
                Role = MessageRole.User,
                Content = content,
                CreatedAtUtc = DateTime.UtcNow
            };

            if (conversation.Title == DefaultTitle)
                conversation.Title = NormalizeTitle(content)!;

            conversation.UpdatedAtUtc = userMessage.CreatedAtUtc;

            await _conversations.AddMessageAsync(userMessage, cancellationToken);
            await _conversations.SaveChangesAsync(cancellationToken);

            var answer = await _ragAnswerService.AnswerAsync(
                tenantId,
                content,
                cancellationToken);

            var sources = answer.Sources
                .Select(chunk => new ChatSourceDto
                {
                    DocumentId = chunk.DocumentId,
                    FileName = chunk.FileName,
                    PageNumber = chunk.PageNumber,
                    ChunkIndex = chunk.ChunkIndex,
                    Score = chunk.Score
                })
                .ToList();

            var assistantMessage = new Message
            {
                Id = Guid.NewGuid(),
                ConversationId = conversation.Id,
                TenantId = tenantId,
                Role = MessageRole.Assistant,
                Content = answer.Content,
                SourcesJson = sources.Count == 0 ? null : JsonSerializer.Serialize(sources),
                InputTokens = answer.Metrics.InputTokens,
                OutputTokens = answer.Metrics.OutputTokens,
                CreatedAtUtc = DateTime.UtcNow
            };

            conversation.UpdatedAtUtc = assistantMessage.CreatedAtUtc;

            await _conversations.AddMessageAsync(assistantMessage, cancellationToken);
            await _conversations.SaveChangesAsync(cancellationToken);

            return new SendMessageResponse
            {
                ConversationId = conversation.Id,
                UserMessage = MapMessage(userMessage),
                AssistantMessage = MapMessage(assistantMessage),
                Metrics = answer.Metrics
            };
        }

        private static string? NormalizeTitle(string? title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return null;

            title = title.Trim().ReplaceLineEndings(" ");

            return title.Length <= MaxTitleLength
                ? title
                : title[..MaxTitleLength];
        }

        private static ConversationDto MapConversation(Conversation conversation) => new()
        {
            Id = conversation.Id,
            Title = conversation.Title,
            Status = conversation.Status.ToString(),
            CreatedAtUtc = conversation.CreatedAtUtc,
            UpdatedAtUtc = conversation.UpdatedAtUtc
        };

        private static MessageDto MapMessage(Message message) => new()
        {
            Id = message.Id,
            Role = message.Role.ToString(),
            Content = message.Content,
            Sources = string.IsNullOrEmpty(message.SourcesJson)
                ? []
                : JsonSerializer.Deserialize<List<ChatSourceDto>>(message.SourcesJson) ?? [],
            CreatedAtUtc = message.CreatedAtUtc
        };
    }
}
