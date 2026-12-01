using SmartSupport.BuildingBlocks.Results;
using SmartSupport.KnowledgeBase.Application.Errors;
using SmartSupport.KnowledgeBase.Application.Interfaces;
using UglyToad.PdfPig;

namespace SmartSupport.KnowledgeBase.Infrastructure.Documents.Processing
{
    public class PdfValidationService : IPdfValidationService
    {
        public Task<Result<int>> ValidateAndGetPageCountAsync(
            Stream stream,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentNullException.ThrowIfNull(stream);

            if (!stream.CanRead)
                return Task.FromResult<Result<int>>(KnowledgeBaseErrors.InvalidPdf);

            if (stream.CanSeek)
                stream.Position = 0;

            int pageCount;

            try
            {
                using var pdfDocument = PdfDocument.Open(stream);
                pageCount = pdfDocument.NumberOfPages;
            }
            catch (Exception)
            {
                // PdfPig throws a variety of exceptions for malformed files.
                return Task.FromResult<Result<int>>(KnowledgeBaseErrors.InvalidPdf);
            }

            if (pageCount == 0)
                return Task.FromResult<Result<int>>(KnowledgeBaseErrors.InvalidPdf);

            return Task.FromResult(Result.Success(pageCount));
        }
    }
}
