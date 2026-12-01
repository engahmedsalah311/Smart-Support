using Microsoft.EntityFrameworkCore;
using SmartSupport.Identity.Application.Interfaces;
using SmartSupport.Identity.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartSupport.Identity.Infrastructure.Persistence.Repositories
{
    public class TenantRepository : ITenantRepository
    {
        private readonly IdentityDbContext _context;

        public TenantRepository(IdentityDbContext context)
        {
            _context = context;
        }

        public Task<bool> ExistsByCodeAsync(
            string tenantCode,
            CancellationToken cancellationToken = default)
        {
            return _context.Tenants.AnyAsync(
                x => x.TenantCode == tenantCode,
                cancellationToken);
        }

        public Task<Tenant?> GetByCodeAsync(
            string tenantCode,
            CancellationToken cancellationToken = default)
        {
            return _context.Tenants.FirstOrDefaultAsync(
                x => x.TenantCode == tenantCode,
                cancellationToken);
        }

        public async Task AddAsync(
            Tenant tenant,
            CancellationToken cancellationToken = default)
        {
            await _context.Tenants.AddAsync(tenant, cancellationToken);
        }
    }
}
