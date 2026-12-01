using SmartSupport.Identity.Application.Interfaces;
using SmartSupport.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartSupport.Identity.Infrastructure.Persistence.Repositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly IdentityDbContext _context;

        public RefreshTokenRepository(IdentityDbContext context)
        {
            _context = context;
        }

        public Task<RefreshToken?> GetByHashAsync(
        string tokenHash,
        CancellationToken cancellationToken = default)
        {
            return _context.RefreshTokens
                .Include(x => x.User)
                    .ThenInclude(x => x.Tenant)
                .FirstOrDefaultAsync(
                    x => x.TokenHash == tokenHash,
                    cancellationToken);
        }

        public async Task AddAsync(
            RefreshToken refreshToken,
            CancellationToken cancellationToken = default)
        {
            await _context.RefreshTokens
                .AddAsync(refreshToken, cancellationToken);
        }

        public async Task<bool> TryRevokeAsync(
            Guid refreshTokenId,
            string replacedByTokenHash,
            DateTime revokedAtUtc,
            CancellationToken cancellationToken = default)
        {
            var affected = await _context.RefreshTokens
                .Where(x => x.Id == refreshTokenId && x.RevokedAtUtc == null)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.RevokedAtUtc, revokedAtUtc)
                    .SetProperty(x => x.ReplacedByTokenHash, replacedByTokenHash),
                    cancellationToken);

            return affected == 1;
        }

        public Task RevokeAllActiveForUserAsync(
            Guid userId,
            DateTime revokedAtUtc,
            CancellationToken cancellationToken = default)
        {
            return _context.RefreshTokens
                .Where(x => x.UserId == userId && x.RevokedAtUtc == null)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.RevokedAtUtc, revokedAtUtc),
                    cancellationToken);
        }
    }
}
