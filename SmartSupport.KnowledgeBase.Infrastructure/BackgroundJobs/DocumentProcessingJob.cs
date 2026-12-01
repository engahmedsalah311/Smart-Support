using SmartSupport.KnowledgeBase.Application.Interfaces;

namespace SmartSupport.KnowledgeBase.Infrastructure.BackgroundJobs
{
    /// <summary>
    /// Hangfire job. TenantId and DocumentId are supplied by the server when the job is
    /// enqueued (from the authenticated JWT) and never from external clients or HttpContext.
    /// </summary>
    public class DocumentProcessingJob
    {
        private readonly IDocumentProcessingService _processingService;

        public DocumentProcessingJob(
            IDocumentProcessingService processingService)
        {
            _processingService = processingService;
        }

        public Task ExecuteAsync(
            Guid documentId,
            Guid tenantId,
            CancellationToken cancellationToken)
        {
            return _processingService.ProcessAsync(
                documentId,
                tenantId,
                cancellationToken);
        }
    }
}
