using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SmartSupport.Chat.Application.AI;
using SmartSupport.Chat.Application.Interfaces;
using SmartSupport.Chat.Application.Services;
using SmartSupport.Chat.Infrastructure.AI;
using SmartSupport.Chat.Infrastructure.AI.Options;
using SmartSupport.Chat.Infrastructure.AI.Providers.Ollama;
using SmartSupport.Chat.Infrastructure.AI.Providers.OpenAI;
using SmartSupport.Chat.Infrastructure.Persistence;
using System.Net.Http.Headers;

namespace SmartSupport.Chat.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddChatModule(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("DefaultConnection is missing.");

            services.AddDbContext<ChatDbContext>(options =>
                options.UseSqlServer(connectionString));

            services.AddScoped<IConversationRepository, ConversationRepository>();
            services.AddScoped<IRagAnswerService, RagAnswerService>();
            services.AddScoped<IChatService, ChatService>();

            services.Configure<AIOptions>(configuration.GetSection(AIOptions.SectionName));
            services.Configure<OllamaOptions>(configuration.GetSection(OllamaOptions.SectionName));
            services.Configure<OpenAIOptions>(configuration.GetSection(OpenAIOptions.SectionName));

            services.AddScoped<ILLMClientResolver, LLMClientResolver>();

            services.AddHttpClient<OllamaChatClient>((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<OllamaOptions>>().Value;
                client.BaseAddress = new Uri(options.BaseUrl);
                client.Timeout = TimeSpan.FromMinutes(5);
            });

            services.AddKeyedScoped<ILLMClient>(
                "Ollama",
                (sp, _) => sp.GetRequiredService<OllamaChatClient>());

            services.AddHttpClient<OpenAIChatClient>((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<OpenAIOptions>>().Value;
                client.BaseAddress = new Uri("https://api.openai.com/v1/");
                client.Timeout = TimeSpan.FromMinutes(5);
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", options.ApiKey);
            });

            services.AddKeyedScoped<ILLMClient>(
                "OpenAI",
                (sp, _) => sp.GetRequiredService<OpenAIChatClient>());

            return services;
        }
    }
}
