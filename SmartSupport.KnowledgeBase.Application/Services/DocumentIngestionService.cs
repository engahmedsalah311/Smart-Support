using SmartSupport.BuildingBlocks.MultiTenancy;
using SmartSupport.BuildingBlocks.Results;
using SmartSupport.KnowledgeBase.Application.DTOs;
using SmartSupport.KnowledgeBase.Application.Errors;
using SmartSupport.KnowledgeBase.Application.Interfaces;
using SmartSupport.KnowledgeBase.Domain.Entities;
using SmartSupport.KnowledgeBase.Domain.Enums;

namespace SmartSupport.KnowledgeBase.Application.Services
{
    public sealed class DocumentIngestionService : IDocumentIngestionService
    {
        private const long MaxFileSizeBytes = 20 * 1024 * 1024;
        private const int MaxPages = 500;

        private readonly IDocumentRepository _repository;
        private readonly IFileStorageService _storage;
        private readonly IPdfValidationService _pdfValidator;
        private readonly IDocumentProcessingQueue _processingQueue;
        private readonly IVectorSearchService _vectorStore;
        private readonly ICurrentTenant _currentTenant;

        public DocumentIngestionService(
            IDocumentRepository repository,
            IFileStorageService storage,
            IPdfValidationService pdfValidator,
            IDocumentProcessingQueue processingQueue,
            IVectorSearchService vectorStore,
            ICurrentTenant currentTenant)
        {
            _repository = repository;
            _storage = storage;
            _pdfValidator = pdfValidator;
            _processingQueue = processingQueue;
            _vectorStore = vectorStore;
            _currentTenant = currentTenant;
        }

        public async Task<Result<DocumentUploadResult>> UploadAsync(
            DocumentUploadRequest request,
            CancellationToken cancellationToken = default)
        {
            var access = EnsureAdmin();
            if (access.IsFailure)
                return access.Error;

            var tenantId = _currentTenant.TenantId;

            if (request.Content is null)
                return KnowledgeBaseErrors.FileRequired;

            if (string.IsNullOrWhiteSpace(request.FileName) ||
                !string.Equals(Path.GetExtension(request.FileName), ".pdf", StringComparison.OrdinalIgnoreCase))
                return KnowledgeBaseErrors.OnlyPdfSupported;

            if (request.FileSizeBytes <= 0)
                return KnowledgeBaseErrors.EmptyFile;

            if (request.FileSizeBytes > MaxFileSizeBytes)
                return KnowledgeBaseErrors.FileTooLarge;

            if (request.Content.CanSeek)
                request.Content.Position = 0;

            var pageCount = await _pdfValidator.ValidateAndGetPageCountAsync(
                request.Content,
                cancellationToken);

            if (pageCount.IsFailure)
                return pageCount.Error;

            if (pageCount.Value > MaxPages)
                return KnowledgeBaseErrors.TooManyPages;

            if (request.Content.CanSeek)
                request.Content.Position = 0;

            var documentId = Guid.NewGuid();
            var storedFileName = $"{documentId:N}.pdf";

            var storageKey = await _storage.SaveAsync(
                tenantId,
                request.Content,
                storedFileName,
                cancellationToken);

            var document = new Document
            {
                Id = documentId,
                TenantId = tenantId,
                FileName = Path.GetFileName(request.FileName),
                StoredFileName = storedFileName,
                FilePath = storageKey,
                ContentType = "application/pdf",
                FileSizeBytes = request.FileSizeBytes,
                TotalPages = pageCount.Value,
                TotalChunks = 0,
                Status = IngestionStatus.Pending,
                CreatedAtUtc = DateTime.UtcNow
            };

            try
            {
                await _repository.AddAsync(document, cancellationToken);
                await _repository.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                await _storage.DeleteAsync(tenantId, storageKey, CancellationToken.None);
                throw;
            }

            // Trusted TenantId (from JWT) and DocumentId are passed explicitly to the background job.
            _processingQueue.Enqueue(document.Id, tenantId);

            return Map(document);
        }

        public async Task<Result> ReprocessAsync(
            Guid documentId,
            CancellationToken cancellationToken = default)
        {
            var access = EnsureAdmin();
            if (access.IsFailure)
                return access;

            var tenantId = _currentTenant.TenantId;

            var document = await _repository.GetByIdAsync(documentId, tenantId, cancellationToken);
            if (document is null)
                return KnowledgeBaseErrors.DocumentNotFound;

            if (document.Status == IngestionStatus.Processing)
                return KnowledgeBaseErrors.DocumentBeingProcessed;

            document.Status = IngestionStatus.Pending;
            document.ErrorMessage = null;
            document.ProcessedAtUtc = null;

            await _repository.SaveChangesAsync(cancellationToken);

            _processingQueue.Enqueue(document.Id, tenantId);

            return Result.Success();
        }

        public async Task<Result<IReadOnlyList<DocumentUploadResult>>> GetDocumentsAsync(
            CancellationToken cancellationToken = default)
        {
            var access = EnsureAdmin();
            if (access.IsFailure)
                return access.Error;

            var documents = await _repository.GetByTenantAsync(
                _currentTenant.TenantId,
                cancellationToken);

            IReadOnlyList<DocumentUploadResult> mapped = documents.Select(Map).ToList();
            return Result.Success(mapped);
        }

        public async Task<Result<DocumentUploadResult>> GetDocumentAsync(
            Guid documentId,
            CancellationToken cancellationToken = default)
        {
            var access = EnsureAdmin();
            if (access.IsFailure)
                return access.Error;

            var document = await _repository.GetByIdAsync(
                documentId,
                _currentTenant.TenantId,
                cancellationToken);

            return document is null
                ? KnowledgeBaseErrors.DocumentNotFound
                : Map(document);
        }

        public async Task<Result> DeleteAsync(
            Guid documentId,
            CancellationToken cancellationToken = default)
        {
            var access = EnsureAdmin();
            if (access.IsFailure)
                return access;

            var tenantId = _currentTenant.TenantId;

            var document = await _repository.GetByIdAsync(documentId, tenantId, cancellationToken);
            if (document is null)
                return KnowledgeBaseErrors.DocumentNotFound;

            if (document.Status == IngestionStatus.Processing)
                return KnowledgeBaseErrors.DocumentBeingProcessed;

            await _vectorStore.DeleteDocumentAsync(tenantId, document.Id, cancellationToken);

            await _repository.DeleteAsync(document, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            await _storage.DeleteAsync(tenantId, document.FilePath, cancellationToken);

            return Result.Success();
        }

        private Result EnsureAdmin()
        {
            if (!_currentTenant.IsAuthenticated)
                return KnowledgeBaseErrors.TenantRequired;

            if (!_currentTenant.IsTenantAdmin)
                return KnowledgeBaseErrors.AdminRequired;

            return Result.Success();
        }

        private static DocumentUploadResult Map(Document document)
        {
            return new DocumentUploadResult
            {
                Id = document.Id,
                FileName = document.FileName,
                FileSizeBytes = document.FileSizeBytes,
                TotalPages = document.TotalPages,
                TotalChunks = document.TotalChunks,
                Status = document.Status,
                ErrorMessage = document.ErrorMessage,
                CreatedAtUtc = document.CreatedAtUtc,
                ProcessedAtUtc = document.ProcessedAtUtc
            };
        }
    }
}
