using SmartSupport.Chat.Application.AI;

namespace SmartSupport.Chat.Application.AI
{
    public interface ILLMClient
    {
        Task<LLMResponse> GenerateAsync(
        string prompt,
        CancellationToken cancellationToken = default);

    }
}
