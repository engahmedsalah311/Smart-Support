using SmartSupport.Chat.Infrastructure.AI.Options;

namespace SmartSupport.Chat.Infrastructure.AI.Providers.Ollama.DTOs
{
    public class OllamaChatRequest
    {
        public string Model { get; set; } = string.Empty;

        public List<OllamaMessage> Messages { get; set; } = [];

        public bool Stream { get; set; }
        public OllamaGenerationOptions Options { get; set; } = new();
    }

    public class OllamaMessage
    {
        public string Role { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;
    }
}
