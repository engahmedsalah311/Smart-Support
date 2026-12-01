using Microsoft.EntityFrameworkCore;
using SmartSupport.Chat.Application.Interfaces;
using SmartSupport.Chat.Domain.Entities;

namespace SmartSupport.Chat.Infrastructure.Persistence
{
    public class ConversationRepository : IConversationRepository
    {
        private readonly ChatDbContext _context;

        public ConversationRepository(ChatDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Conversation conversation, CancellationToken cancellationToken = default)
            => await _context.Conversations.AddAsync(conversation, cancellationToken);

        public async Task AddMessageAsync(Message message, CancellationToken cancellationToken = default)
            => await _context.Messages.AddAsync(message, cancellationToken);

        public Task<Conversation?> GetOwnedAsync(
            Guid conversationId,
            Guid tenantId,
            Guid userId,
            bool includeMessages,
            CancellationToken cancellationToken = default)
        {
            IQueryable<Conversation> query = _context.Conversations.Where(x =>
                x.Id == conversationId &&
                x.TenantId == tenantId &&
                x.UserId == userId);

            if (includeMessages)
            {
                query = query
                    .AsNoTracking()
                    .Include(x => x.Messages
                        .Where(m => m.TenantId == tenantId)
                        .OrderBy(m => m.CreatedAtUtc));
            }

            return query.FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<Conversation>> ListOwnedAsync(
            Guid tenantId,
            Guid userId,
            CancellationToken cancellationToken = default)
            => await _context.Conversations
                .AsNoTracking()
                .Where(x => x.TenantId == tenantId && x.UserId == userId)
                .OrderByDescending(x => x.UpdatedAtUtc)
                .ToListAsync(cancellationToken);

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
            => _context.SaveChangesAsync(cancellationToken);
    }
}
