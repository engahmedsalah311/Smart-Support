using System;
using System.Collections.Generic;
using System.Text;

namespace SmartSupport.KnowledgeBase.Application.Interfaces
{
    public interface IDocumentProcessingService
    {
        Task ProcessAsync(
            Guid documentId,
            Guid tenantId,
            CancellationToken cancellationToken = default);
    }
}
