using SmartSupport.KnowledgeBase.Application.DTOs;

namespace SmartSupport.KnowledgeBase.Application.Interfaces
{
    public interface IVectorSearchService
    {
        /// <summary>
        /// Searches only chunks whose payload tenant_id equals <paramref name="tenantId"/>.
        /// </summary>
        Task<List<RetrievedChunk>> SearchAsync(
            Guid tenantId,
            float[] queryVector,
            int limit = 5,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Deletes all vectors belonging to the given document of the given tenant.
        /// </summary>
        Task DeleteDocumentAsync(
            Guid tenantId,
            Guid documentId,
            CancellationToken cancellationToken = default);
    }
}
