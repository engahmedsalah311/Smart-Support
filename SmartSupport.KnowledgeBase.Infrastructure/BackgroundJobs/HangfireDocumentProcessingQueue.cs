using Hangfire;
using SmartSupport.KnowledgeBase.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartSupport.KnowledgeBase.Infrastructure.BackgroundJobs
{
    public class HangfireDocumentProcessingQueue
    : IDocumentProcessingQueue
    {
        private readonly IBackgroundJobClient _backgroundJobClient;

        public HangfireDocumentProcessingQueue(
            IBackgroundJobClient backgroundJobClient)
        {
            _backgroundJobClient = backgroundJobClient;
        }

        public void Enqueue(Guid documentId, Guid tenantId)
        {
            _backgroundJobClient.Enqueue<DocumentProcessingJob>(
                job => job.ExecuteAsync(documentId, tenantId, CancellationToken.None));
        }
    }
}
