namespace SmartSupport.KnowledgeBase.Infrastructure.Embeddings.Ollama.DTOs
{
    public class OllamaEmbeddingRequest
    {
        public string Model { get; set; } = string.Empty;
        public string Input { get; set; } = string.Empty;

    }
}
