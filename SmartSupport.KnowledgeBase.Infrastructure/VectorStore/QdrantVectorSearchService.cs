using Microsoft.Extensions.Options;
using Qdrant.Client;
using Qdrant.Client.Grpc;
using SmartSupport.KnowledgeBase.Application.Interfaces;
using SmartSupport.KnowledgeBase.Application.DTOs;
using SmartSupport.KnowledgeBase.Infrastructure.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartSupport.KnowledgeBase.Infrastructure.VectorStore
{
    public sealed class QdrantVectorSearchService : IVectorSearchService
    {
        private readonly QdrantClient _qdrantClient;
        private readonly QdrantOptions _options;

        public QdrantVectorSearchService(
            QdrantClient qdrantClient,
            IOptions<QdrantOptions> options)
        {
            _qdrantClient = qdrantClient;
            _options = options.Value;
        }

        public async Task<List<RetrievedChunk>> SearchAsync(
            Guid tenantId,
            float[] queryVector,
            int limit = 5,
            CancellationToken cancellationToken = default)
        {
            if (tenantId == Guid.Empty)
                throw new UnauthorizedAccessException(
                    "Tenant context is required.");

            if (queryVector is null || queryVector.Length != 768)
                throw new ArgumentException(
                    "Query vector must contain 768 dimensions.",
                    nameof(queryVector));

            if (limit <= 0)
                throw new ArgumentOutOfRangeException(nameof(limit));

            var tenantFilter = new Filter
            {
                Must =
            {
                new Condition
                {
                    Field = new FieldCondition
                    {
                        Key = "tenant_id",
                        Match = new Match
                        {
                            Keyword = tenantId.ToString()
                        }
                    }
                }
            }
            };

            var results = await _qdrantClient.QueryAsync(
                collectionName: _options.CollectionName,
                query: queryVector,
                filter: tenantFilter,
                limit: (ulong)limit,
                payloadSelector: true,
                cancellationToken: cancellationToken);

            var chunks = new List<RetrievedChunk>();

            foreach (var result in results)
            {
                if (result.Score < 0.20f)
                    continue;

                var payload = result.Payload;

                // Defense in depth.
                if (!payload.TryGetValue("tenant_id", out var tenantPayload) ||
                    tenantPayload.StringValue != tenantId.ToString())
                {
                    continue;
                }

                chunks.Add(new RetrievedChunk
                {
                    DocumentId = Guid.Parse(
                        payload["document_id"].StringValue),

                    FileName = payload["file_name"].StringValue,

                    ChunkIndex = (int)payload["chunk_index"].IntegerValue,

                    PageNumber = (int)payload["page_number"].IntegerValue,

                    Text = payload["text"].StringValue,

                    Score = result.Score
                });
            }

            return chunks;
        }

        public async Task DeleteDocumentAsync(
            Guid tenantId,
            Guid documentId,
            CancellationToken cancellationToken = default)
        {
            if (tenantId == Guid.Empty)
                throw new UnauthorizedAccessException(
                    "Tenant context is required.");

            var filter = new Filter
            {
                Must =
                {
                    KeywordCondition("tenant_id", tenantId.ToString()),
                    KeywordCondition("document_id", documentId.ToString())
                }
            };

            await _qdrantClient.DeleteAsync(
                _options.CollectionName,
                filter,
                wait: true,
                cancellationToken: cancellationToken);
        }

        private static Condition KeywordCondition(string key, string value)
        {
            return new Condition
            {
                Field = new FieldCondition
                {
                    Key = key,
                    Match = new Match { Keyword = value }
                }
            };
        }
    }
}
