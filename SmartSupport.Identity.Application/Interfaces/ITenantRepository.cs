using SmartSupport.Identity.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartSupport.Identity.Application.Interfaces
{
    public interface ITenantRepository
    {
        Task<bool> ExistsByCodeAsync(
            string tenantCode,
            CancellationToken cancellationToken = default);

        Task<Tenant?> GetByCodeAsync(
            string tenantCode,
            CancellationToken cancellationToken = default);

        Task AddAsync(
            Tenant tenant,
            CancellationToken cancellationToken = default);
    }
}
