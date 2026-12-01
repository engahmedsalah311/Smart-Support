using SmartSupport.BuildingBlocks.Results;
using SmartSupport.Chat.Application.DTOs;

namespace SmartSupport.Chat.Application.Interfaces
{
    /// <summary>
    /// Chat use cases for the current authenticated user. Tenant and user identity are
    /// resolved from ICurrentTenant and are never accepted from callers.
    /// </summary>
    public interface IChatService
    {
        Task<Result<ConversationDto>> CreateConversationAsync(
            CreateConversationRequest request,
            CancellationToken cancellationToken = default);

        Task<Result<IReadOnlyList<ConversationDto>>> ListConversationsAsync(
            CancellationToken cancellationToken = default);

        Task<Result<ConversationDetailsDto>> GetConversationAsync(
            Guid conversationId,
            CancellationToken cancellationToken = default);

        Task<Result<SendMessageResponse>> SendMessageAsync(
            Guid conversationId,
            SendMessageRequest request,
            CancellationToken cancellationToken = default);
    }
}
