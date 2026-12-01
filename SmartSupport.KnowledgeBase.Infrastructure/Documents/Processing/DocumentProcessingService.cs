using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Qdrant.Client;
using Qdrant.Client.Grpc;
using SmartSupport.KnowledgeBase.Application.Interfaces;
using SmartSupport.KnowledgeBase.Domain.Enums;
using SmartSupport.KnowledgeBase.Infrastructure.Documents.Chunking;
using SmartSupport.KnowledgeBase.Infrastructure.Documents.Extraction;
using SmartSupport.KnowledgeBase.Infrastructure.Options;
using SmartSupport.KnowledgeBase.Infrastructure.Persistence;
using System.Security.Cryptography;
using System.Text;

namespace SmartSupport.KnowledgeBase.Infrastructure.Documents.Processing
{
    public sealed class DocumentProcessingService
    : IDocumentProcessingService
    {
        private readonly KnowledgeBaseDbContext _dbContext;
        private readonly PdfTextExtractor _pdfTextExtractor;
        private readonly TextChunker _textChunker;
        private readonly IEmbeddingClient _embeddingClient;
        private readonly IFileStorageService _fileStorageService;
        private readonly QdrantClient _qdrantClient;
        private readonly QdrantOptions _qdrantOptions;
        private readonly IVectorSearchService _vectorStore;
        private readonly ILogger<DocumentProcessingService> _logger;

        public DocumentProcessingService(
            KnowledgeBaseDbContext dbContext,
            PdfTextExtractor pdfTextExtractor,
            TextChunker textChunker,
            IEmbeddingClient embeddingClient,
            IFileStorageService fileStorageService,
            QdrantClient qdrantClient,
            IOptions<QdrantOptions> qdrantOptions,
            IVectorSearchService vectorStore,
            ILogger<DocumentProcessingService> logger)
        {
            _vectorStore = vectorStore;
            _dbContext = dbContext;
            _pdfTextExtractor = pdfTextExtractor;
            _textChunker = textChunker;
            _embeddingClient = embeddingClient;
            _fileStorageService = fileStorageService;
            _qdrantClient = qdrantClient;
            _qdrantOptions = qdrantOptions.Value;
            _logger = logger;
        }

        public async Task ProcessAsync(
            Guid documentId,
            Guid tenantId,
            CancellationToken cancellationToken = default)
        {
            var document = await _dbContext.Documents
                .FirstOrDefaultAsync(
                    x => x.Id == documentId && x.TenantId == tenantId,
                    cancellationToken);

            if (document is null)
            {
                throw new InvalidOperationException(
                    $"Document {documentId} was not found for this tenant.");
            }

            try
            {
                document.Status = IngestionStatus.Processing;
                document.ErrorMessage = null;

                await _dbContext.SaveChangesAsync(cancellationToken);

                // 1. Read the PDF from tenant-specific storage.
                await using var pdfStream =
                    await _fileStorageService.OpenReadAsync(
                        tenantId,
                        document.FilePath,
                        cancellationToken);

                // 2. Extract text from PDF.
                var pages = _pdfTextExtractor.Extract(pdfStream);

                // 3. Split extracted text into chunks.
                var chunks = _textChunker.ChunkPages(pages);

                if (chunks.Count == 0)
                {
                    throw new InvalidOperationException(
                        "No text chunks were generated from the PDF.");
                }

                // 4. Generate embeddings and prepare Qdrant points.
                var points = new List<PointStruct>();

                foreach (var chunk in chunks)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    var embedding =
                        await _embeddingClient.GenerateEmbeddingAsync(
                            $"search_document: {chunk.Text}",
                            cancellationToken);

                    points.Add(new PointStruct
                    {
                        Id = CreatePointId(document.Id, chunk.ChunkIndex),

                        Vectors = embedding,

                        Payload =
                    {
                        ["tenant_id"] = tenantId.ToString(),
                        ["document_id"] = document.Id.ToString(),
                        ["file_name"] = document.FileName,
                        ["chunk_index"] = chunk.ChunkIndex,
                        ["page_number"] = chunk.PageNumber,
                        ["text"] = chunk.Text
                    }
                    });
                }

                // 5. Store vectors and payloads in Qdrant.
                await _qdrantClient.UpsertAsync(
                    _qdrantOptions.CollectionName,
                    points,
                    cancellationToken: cancellationToken);

                // 6. On reprocessing, remove leftover chunks from a previous run that produced more chunks.
                await _qdrantClient.DeleteAsync(
                    _qdrantOptions.CollectionName,
                    new Filter
                    {
                        Must =
                        {
                            new Condition { Field = new FieldCondition { Key = "tenant_id", Match = new Match { Keyword = tenantId.ToString() } } },
                            new Condition { Field = new FieldCondition { Key = "document_id", Match = new Match { Keyword = document.Id.ToString() } } },
                            new Condition { Field = new FieldCondition { Key = "chunk_index", Range = new Qdrant.Client.Grpc.Range { Gte = chunks.Count } } }
                        }
                    },
                    wait: true,
                    cancellationToken: cancellationToken);

                // 6. Mark document as completed.
                document.TotalChunks = chunks.Count;
                document.Status = IngestionStatus.Completed;
                document.ProcessedAtUtc = DateTime.UtcNow;

                await _dbContext.SaveChangesAsync(cancellationToken);

                _logger.LogInformation(
                    "Document {DocumentId} for Tenant {TenantId} processed. Chunks: {ChunkCount}",
                    documentId,
                    tenantId,
                    chunks.Count);
            }
            catch (Exception ex)
            {
                document.Status = IngestionStatus.Failed;
                document.ErrorMessage = ex.Message;

                await _dbContext.SaveChangesAsync(
                    CancellationToken.None);

                _logger.LogError(
                    ex,
                    "Failed to process Document {DocumentId} for Tenant {TenantId}",
                    documentId,
                    tenantId);

                throw;
            }
        }

        private static Guid CreatePointId(
            Guid documentId,
            int chunkIndex)
        {
            var input = Encoding.UTF8.GetBytes(
                $"{documentId:N}:{chunkIndex}");

            var hash = SHA256.HashData(input);

            return new Guid(hash.AsSpan(0, 16));
        }
    }
}
