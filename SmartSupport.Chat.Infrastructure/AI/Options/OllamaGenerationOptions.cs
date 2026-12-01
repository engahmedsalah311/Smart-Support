using System.Text.Json.Serialization;

namespace SmartSupport.Chat.Infrastructure.AI.Options
{
    public class OllamaGenerationOptions
    {
        [JsonPropertyName("num_predict")]
        public int NumPredict { get; set; } = 256;
    }
}
