using SmartSupport.Chat.Domain.Entities;

namespace SmartSupport.Chat.Application.Interfaces
{
    /// <summary>
    /// All queries are scoped by TenantId and UserId so ownership is enforced at the data-access level.
    /// </summary>
    public interface IConversationRepository
    {
        Task AddAsync(
            Conversation conversation,
            CancellationToken cancellationToken = default);

        Task AddMessageAsync(
            Message message,
            CancellationToken cancellationToken = default);

        Task<Conversation?> GetOwnedAsync(
            Guid conversationId,
            Guid tenantId,
            Guid userId,
            bool includeMessages,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Conversation>> ListOwnedAsync(
            Guid tenantId,
            Guid userId,
            CancellationToken cancellationToken = default);

        Task SaveChangesAsync(
            CancellationToken cancellationToken = default);
    }
}
