using SmartSupport.KnowledgeBase.Domain.Enums;

namespace SmartSupport.KnowledgeBase.Application.DTOs
{
    public class DocumentUploadResult
    {
        public Guid Id { get; set; }

        public string FileName { get; set; } = string.Empty;

        public long FileSizeBytes { get; set; }

        public int TotalPages { get; set; }

        public int TotalChunks { get; set; }

        public IngestionStatus Status { get; set; }

        public string? ErrorMessage { get; set; }

        public DateTime CreatedAtUtc { get; set; }

        public DateTime? ProcessedAtUtc { get; set; }
    }
}
