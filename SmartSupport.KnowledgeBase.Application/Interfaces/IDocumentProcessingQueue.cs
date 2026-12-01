using System;
using System.Collections.Generic;
using System.Text;

namespace SmartSupport.KnowledgeBase.Application.Interfaces
{
    public interface IDocumentProcessingQueue
    {
        void Enqueue(Guid documentId, Guid tenantId);
    }
}
