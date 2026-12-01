namespace SmartSupport.Chat.Application.AI
{
    public class LLMResponse
    {
        public string Content { get; set; } = string.Empty;

        public LLMMetrics? Metrics { get; set; }

    }
}
