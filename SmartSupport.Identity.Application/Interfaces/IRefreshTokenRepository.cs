using SmartSupport.Identity.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartSupport.Identity.Application.Interfaces
{
    public interface IRefreshTokenRepository
    {
        Task<RefreshToken?> GetByHashAsync(
            string tokenHash,
            CancellationToken cancellationToken = default);

        Task AddAsync(
            RefreshToken refreshToken,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Atomically revokes the token only if it is still active.
        /// Returns false when another request already revoked it.
        /// </summary>
        Task<bool> TryRevokeAsync(
            Guid refreshTokenId,
            string replacedByTokenHash,
            DateTime revokedAtUtc,
            CancellationToken cancellationToken = default);

        Task RevokeAllActiveForUserAsync(
            Guid userId,
            DateTime revokedAtUtc,
            CancellationToken cancellationToken = default);
    }
}
