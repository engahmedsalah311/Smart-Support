using Microsoft.EntityFrameworkCore;
using SmartSupport.KnowledgeBase.Application.Interfaces;
using SmartSupport.KnowledgeBase.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartSupport.KnowledgeBase.Infrastructure.Persistence.Repositories
{
    public class DocumentRepository : IDocumentRepository
    {
        private readonly KnowledgeBaseDbContext _context;

        public DocumentRepository(KnowledgeBaseDbContext context)
        {
            _context = context;
        }

        public Task AddAsync(
            Document document,
            CancellationToken cancellationToken = default)
        {
            return _context.Documents.AddAsync(
                document,
                cancellationToken).AsTask();
        }

        public Task<Document?> GetByIdAsync(
            Guid documentId,
            Guid tenantId,
            CancellationToken cancellationToken = default)
        {
            return _context.Documents.FirstOrDefaultAsync(
                x => x.Id == documentId && x.TenantId == tenantId,
                cancellationToken);
        }

        public async Task<IReadOnlyList<Document>> GetByTenantAsync(
            Guid tenantId,
            CancellationToken cancellationToken = default)
        {
            return await _context.Documents
                .AsNoTracking()
                .Where(x => x.TenantId == tenantId)
                .OrderByDescending(x => x.CreatedAtUtc)
                .ToListAsync(cancellationToken);
        }

        public Task DeleteAsync(
            Document document,
            CancellationToken cancellationToken = default)
        {
            _context.Documents.Remove(document);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            return _context.SaveChangesAsync(cancellationToken);
        }
    }
}
