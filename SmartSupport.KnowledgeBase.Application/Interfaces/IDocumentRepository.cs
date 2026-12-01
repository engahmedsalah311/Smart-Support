using SmartSupport.KnowledgeBase.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartSupport.KnowledgeBase.Application.Interfaces
{
    public interface IDocumentRepository
    {
        Task AddAsync(
            Document document,
            CancellationToken cancellationToken = default);

        Task<Document?> GetByIdAsync(
            Guid documentId,
            Guid tenantId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Document>> GetByTenantAsync(
            Guid tenantId,
            CancellationToken cancellationToken = default);

        Task DeleteAsync(
            Document document,
            CancellationToken cancellationToken = default);

        Task SaveChangesAsync(
            CancellationToken cancellationToken = default);
    }
}
