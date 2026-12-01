using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using SmartSupport.KnowledgeBase.Application.Interfaces;
using SmartSupport.KnowledgeBase.Infrastructure.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartSupport.KnowledgeBase.Infrastructure.Storage
{
    public class LocalFileStorageService : IFileStorageService
    {
        private readonly string _documentsPath;

        public LocalFileStorageService(
            IHostEnvironment environment,
            IOptions<StorageOptions> options)
        {
            _documentsPath = Path.GetFullPath(
                Path.Combine(
                    environment.ContentRootPath,
                    options.Value.DocumentsPath));
        }

        public async Task<string> SaveAsync(
            Guid tenantId,
            Stream content,
            string fileName,
            CancellationToken cancellationToken = default)
        {
            ValidateTenant(tenantId);
            ValidateStorageKey(fileName);

            var tenantPath = GetTenantPath(tenantId);

            Directory.CreateDirectory(tenantPath);

            var filePath = Path.Combine(tenantPath, fileName);

            await using var fileStream = new FileStream(
                filePath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 81920,
                useAsync: true);

            await content.CopyToAsync(fileStream, cancellationToken);

            return fileName;
        }

        public Task<Stream> OpenReadAsync(
            Guid tenantId,
            string storageKey,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            ValidateTenant(tenantId);
            ValidateStorageKey(storageKey);

            var filePath = Path.Combine(
                GetTenantPath(tenantId),
                storageKey);

            Stream stream = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                bufferSize: 81920,
                useAsync: true);

            return Task.FromResult(stream);
        }

        public Task DeleteAsync(
            Guid tenantId,
            string storageKey,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            ValidateTenant(tenantId);
            ValidateStorageKey(storageKey);

            var filePath = Path.Combine(
                GetTenantPath(tenantId),
                storageKey);

            if (File.Exists(filePath))
                File.Delete(filePath);

            return Task.CompletedTask;
        }

        private string GetTenantPath(Guid tenantId)
        {
            return Path.Combine(
                _documentsPath,
                tenantId.ToString("N"));
        }

        private static void ValidateTenant(Guid tenantId)
        {
            if (tenantId == Guid.Empty)
                throw new ArgumentException(
                    "Valid TenantId is required.",
                    nameof(tenantId));
        }

        private static void ValidateStorageKey(string storageKey)
        {
            if (string.IsNullOrWhiteSpace(storageKey) ||
                Path.GetFileName(storageKey) != storageKey)
            {
                throw new ArgumentException(
                    "Invalid storage key.",
                    nameof(storageKey));
            }
        }
    }
}
