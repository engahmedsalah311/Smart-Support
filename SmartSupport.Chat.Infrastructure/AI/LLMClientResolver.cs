using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SmartSupport.Chat.Application.AI;
using SmartSupport.Chat.Infrastructure.AI.Options;

namespace SmartSupport.Chat.Infrastructure.AI
{
    public class LLMClientResolver : ILLMClientResolver
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly AIOptions _options;

        public LLMClientResolver(
            IServiceProvider serviceProvider,
            IOptions<AIOptions> options)
        {
            _serviceProvider = serviceProvider;
            _options = options.Value;
        }

        public ILLMClient Resolve()
        {
            return _options.LLMProvider.ToLowerInvariant() switch
            {
                "ollama" => _serviceProvider
                    .GetRequiredKeyedService<ILLMClient>("Ollama"),

                "openai" => _serviceProvider
                    .GetRequiredKeyedService<ILLMClient>("OpenAI"),

                _ => throw new InvalidOperationException(
                    $"Unsupported LLM Provider: {_options.LLMProvider}")
            };
        }
    }
}
