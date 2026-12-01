using SmartSupport.BuildingBlocks.Results;

namespace SmartSupport.KnowledgeBase.Application.Interfaces
{
    public interface IPdfValidationService
    {
        Task<Result<int>> ValidateAndGetPageCountAsync(
            Stream stream,
            CancellationToken cancellationToken = default);
    }
}
