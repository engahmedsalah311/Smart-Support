using System;
using System.Collections.Generic;
using System.Text;

namespace SmartSupport.KnowledgeBase.Application.Interfaces
{
    public interface IEmbeddingClient
    {
        Task<float[]> GenerateEmbeddingAsync(
            string text,
            CancellationToken cancellationToken = default);
    }
}
