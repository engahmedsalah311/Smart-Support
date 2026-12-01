using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace SmartSupport.KnowledgeBase.Infrastructure.Documents.Extraction
{
    public class PdfTextExtractor
    {
        public List<ExtractedPdfPage> Extract(Stream stream)
        {
            ArgumentNullException.ThrowIfNull(stream);

            if (!stream.CanRead)
                throw new ArgumentException("Stream is not readable.");

            if (stream.CanSeek)
                stream.Position = 0;

            var extractedPages = new List<ExtractedPdfPage>();

            using var document = PdfDocument.Open(stream);

            foreach (var page in document.GetPages())
            {
                var text = ContentOrderTextExtractor.GetText(page);

                extractedPages.Add(new ExtractedPdfPage
                {
                    PageNumber = page.Number,
                    Text = text
                });
            }

            return extractedPages;
        }
    }
}
