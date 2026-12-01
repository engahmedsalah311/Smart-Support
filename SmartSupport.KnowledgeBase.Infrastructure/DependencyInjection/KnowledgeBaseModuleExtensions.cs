using Hangfire;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Qdrant.Client;
using SmartSupport.KnowledgeBase.Application.Interfaces;
using SmartSupport.KnowledgeBase.Application.Services;
using SmartSupport.KnowledgeBase.Infrastructure.BackgroundJobs;
using SmartSupport.KnowledgeBase.Infrastructure.Documents.Chunking;
using SmartSupport.KnowledgeBase.Infrastructure.Documents.Extraction;
using SmartSupport.KnowledgeBase.Infrastructure.Documents.Processing;
using SmartSupport.KnowledgeBase.Infrastructure.Embeddings.Ollama;
using SmartSupport.KnowledgeBase.Infrastructure.Options;
using SmartSupport.KnowledgeBase.Infrastructure.Persistence;
using SmartSupport.KnowledgeBase.Infrastructure.Persistence.Repositories;
using SmartSupport.KnowledgeBase.Infrastructure.Storage;
using SmartSupport.KnowledgeBase.Infrastructure.Tokenization;
using SmartSupport.KnowledgeBase.Infrastructure.VectorStore;

namespace SmartSupport.KnowledgeBase.Infrastructure.DependencyInjection
{
    public static class KnowledgeBaseModuleExtensions
    {
        public static IServiceCollection AddKnowledgeBase(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "DefaultConnection is missing.");

            services.AddDbContext<KnowledgeBaseDbContext>(options =>
                options.UseSqlServer(connectionString));

            // Options
            services.Configure<StorageOptions>(configuration.GetSection(StorageOptions.SectionName));
            services.Configure<QdrantOptions>(configuration.GetSection(QdrantOptions.SectionName));
            services.Configure<OllamaOptions>(configuration.GetSection(OllamaOptions.SectionName));

            // Qdrant (thread-safe, single instance)
            services.AddSingleton(sp =>
            {
                var options = sp.GetRequiredService<IOptions<QdrantOptions>>().Value;
                return new QdrantClient(options.Host);
            });

            // Hangfire
            services.AddHangfire(config => config
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseSqlServerStorage(connectionString));

            services.AddHangfireServer();

            // Persistence and storage
            services.AddScoped<IDocumentRepository, DocumentRepository>();
            services.AddScoped<IFileStorageService, LocalFileStorageService>();

            // PDF pipeline
            services.AddSingleton<TokenizerService>();
            services.AddSingleton<TextChunker>();
            services.AddSingleton<PdfTextExtractor>();
            services.AddScoped<IPdfValidationService, PdfValidationService>();
            services.AddScoped<IDocumentProcessingService, DocumentProcessingService>();
            services.AddScoped<IDocumentProcessingQueue, HangfireDocumentProcessingQueue>();
            services.AddScoped<DocumentProcessingJob>();
            services.AddScoped<IDocumentIngestionService, DocumentIngestionService>();

            // Retrieval
            services.AddScoped<IVectorSearchService, QdrantVectorSearchService>();
            services.AddHttpClient<IEmbeddingClient, OllamaEmbeddingClient>(client =>
                client.Timeout = TimeSpan.FromMinutes(2));

            return services;
        }
    }
}
