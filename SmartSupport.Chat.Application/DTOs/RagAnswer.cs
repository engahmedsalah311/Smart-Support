using SmartSupport.KnowledgeBase.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartSupport.Chat.Application.DTOs
{
    public record RagAnswer(
        string Content,
        IReadOnlyList<RetrievedChunk> Sources,
        ChatMetricsDto Metrics);
}
