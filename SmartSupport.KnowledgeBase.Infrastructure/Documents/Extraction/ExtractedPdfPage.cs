namespace SmartSupport.KnowledgeBase.Infrastructure.Documents.Extraction
{
    public class ExtractedPdfPage
    {
        public int PageNumber { get; set; }

        public string Text { get; set; } = string.Empty;
    }
}
