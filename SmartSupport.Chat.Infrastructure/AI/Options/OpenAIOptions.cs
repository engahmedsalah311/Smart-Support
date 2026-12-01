namespace SmartSupport.Chat.Infrastructure.AI.Options
{
    public class OpenAIOptions
    {
        public const string SectionName = "OpenAI";

        public string ApiKey { get; set; } = string.Empty;

        public string Model { get; set; } = "gpt-6-luna";

    }
}
