using SmartSupport.Identity.Application.Interfaces;
using SmartSupport.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartSupport.Identity.Infrastructure.Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IdentityDbContext _context;

        public UserRepository(IdentityDbContext context)
        {
            _context = context;
        }

        public Task<User?> GetByTenantCodeAndEmailAsync(
            string tenantCode,
            string email,
            CancellationToken cancellationToken = default)
        {
            return _context.Users
                .Include(x => x.Tenant)
                .FirstOrDefaultAsync(
                    x => x.Tenant.TenantCode == tenantCode &&
                         x.Email == email,
                    cancellationToken);
        }

        public Task<User?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            return _context.Users
                .FirstOrDefaultAsync(
                    x => x.Id == id,
                    cancellationToken);
        }

        public async Task AddAsync(
            User user,
            CancellationToken cancellationToken = default)
        {
            await _context.Users.AddAsync(user, cancellationToken);
        }
    }
}
