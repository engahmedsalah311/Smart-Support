using SmartSupport.BuildingBlocks.Results;
using SmartSupport.KnowledgeBase.Application.DTOs;

namespace SmartSupport.KnowledgeBase.Application.Interfaces
{
    /// <summary>
    /// Document management for the current tenant. The tenant is always resolved from
    /// ICurrentTenant (validated JWT) and is never accepted from callers.
    /// </summary>
    public interface IDocumentIngestionService
    {
        Task<Result<DocumentUploadResult>> UploadAsync(
            DocumentUploadRequest request,
            CancellationToken cancellationToken = default);

        Task<Result> ReprocessAsync(
            Guid documentId,
            CancellationToken cancellationToken = default);

        Task<Result<IReadOnlyList<DocumentUploadResult>>> GetDocumentsAsync(
            CancellationToken cancellationToken = default);

        Task<Result<DocumentUploadResult>> GetDocumentAsync(
            Guid documentId,
            CancellationToken cancellationToken = default);

        Task<Result> DeleteAsync(
            Guid documentId,
            CancellationToken cancellationToken = default);
    }
}
