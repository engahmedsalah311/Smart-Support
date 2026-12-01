using System;
using System.Collections.Generic;
using System.Text;

namespace SmartSupport.KnowledgeBase.Application.Interfaces
{
    public interface IFileStorageService
    {
        Task<string> SaveAsync(
            Guid tenantId,
            Stream content,
            string fileName,
            CancellationToken cancellationToken = default);

        Task<Stream> OpenReadAsync(
            Guid tenantId,
            string storageKey,
            CancellationToken cancellationToken = default);

        Task DeleteAsync(
            Guid tenantId,
            string storageKey,
            CancellationToken cancellationToken = default);
    }
}
