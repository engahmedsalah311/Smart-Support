
using Microsoft.Extensions.Options;
using SmartSupport.KnowledgeBase.Application.Interfaces;
using SmartSupport.KnowledgeBase.Infrastructure.Embeddings.Ollama.DTOs;
using SmartSupport.KnowledgeBase.Infrastructure.Options;
using System.Net.Http.Json;
namespace SmartSupport.KnowledgeBase.Infrastructure.Embeddings.Ollama
{
    public class OllamaEmbeddingClient : IEmbeddingClient
    {
        private readonly HttpClient _httpClient;
        private readonly OllamaOptions _options;

        public OllamaEmbeddingClient(HttpClient httpClient, IOptions<OllamaOptions> options)
        {
            _httpClient = httpClient;
            _options = options.Value;
        }

        public async Task<float[]> GenerateEmbeddingAsync(string text, CancellationToken cancellationToken = default)
        {
            var request = new OllamaEmbeddingRequest
            {
                Model = _options.EmbeddingModel,
                Input = text
            };

            var response = await _httpClient.PostAsJsonAsync(
                _options.EmbeddingUrl,
                request,
                cancellationToken);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.
                ReadFromJsonAsync<OllamaEmbeddingResponse>(cancellationToken: cancellationToken);

            return result?.Embeddings.FirstOrDefault()?.ToArray()
            ?? throw new InvalidOperationException(
                "Ollama returned an empty embedding.");

        }
    }
}
