using SmartSupport.Identity.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartSupport.Identity.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByTenantCodeAndEmailAsync(
        string tenantCode,
        string email,
        CancellationToken cancellationToken = default);

        Task<User?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default);

        Task AddAsync(
            User user,
            CancellationToken cancellationToken = default);
    }
}
