using SmartSupport.BuildingBlocks.Exceptions;
using SmartSupport.BuildingBlocks.Results;
using SmartSupport.Identity.Application.DTOs;
using SmartSupport.Identity.Application.Errors;
using SmartSupport.Identity.Application.Interfaces;
using SmartSupport.Identity.Domain.Entities;

namespace SmartSupport.Identity.Application.Services
{
    public class AuthService : IAuthService
    {
        private const int MinimumPasswordLength = 8;

        private readonly IUserRepository _users;
        private readonly ITenantRepository _tenants;
        private readonly IRefreshTokenRepository _refreshTokens;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenGenerator _jwtGenerator;
        private readonly IRefreshTokenGenerator _refreshGenerator;
        private readonly IJwtOptions _jwtOptions;

        public AuthService(
            IUserRepository users,
            ITenantRepository tenants,
            IRefreshTokenRepository refreshTokens,
            IUnitOfWork unitOfWork,
            IPasswordHasher passwordHasher,
            IJwtTokenGenerator jwtGenerator,
            IRefreshTokenGenerator refreshGenerator,
            IJwtOptions jwtOptions)
        {
            _users = users;
            _tenants = tenants;
            _refreshTokens = refreshTokens;
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _jwtGenerator = jwtGenerator;
            _refreshGenerator = refreshGenerator;
            _jwtOptions = jwtOptions;
        }

        public async Task<Result<AuthResponse>> RegisterAsync(
            RegisterRequest request,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.CompanyName) ||
                string.IsNullOrWhiteSpace(request.TenantCode) ||
                string.IsNullOrWhiteSpace(request.FullName) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return IdentityErrors.RegistrationFieldsRequired;
            }

            if (request.Password.Length < MinimumPasswordLength)
            {
                return IdentityErrors.WeakPassword;
            }

            var companyName = request.CompanyName.Trim();
            var tenantCode = NormalizeTenantCode(request.TenantCode);
            var email = NormalizeEmail(request.Email);
            var fullName = request.FullName.Trim();

            var now = DateTime.UtcNow;

            var existingTenant = await _tenants.GetByCodeAsync(
                tenantCode, cancellationToken);

            if (existingTenant is not null)
            {
                if (!string.Equals(
                        existingTenant.Name.Trim(),
                        companyName,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return IdentityErrors.DuplicateTenantCode;
                }

                return await RegisterTenantUserAsync(
                    existingTenant, fullName, email, request.Password, now, cancellationToken);
            }

            var tenant = new Tenant
            {
                Id = Guid.NewGuid(),
                Name = companyName,
                TenantCode = tenantCode,
                IsActive = true,
                CreatedAtUtc = now,
                LogoURL = "any"
            };

            var user = new User
            {
                Id = Guid.NewGuid(),
                TenantId = tenant.Id,
                Tenant = tenant,
                FullName = fullName,
                Email = email,
                PasswordHash = _passwordHasher.HashPassword(request.Password),
                IsActive = true,
                IsTenantAdmin = true,
                CreatedAtUtc = now
            };

            tenant.Users.Add(user);

            // Tenant, first admin user and refresh token are persisted in a single
            // SaveChanges call, which EF Core executes inside one database transaction.
            await _tenants.AddAsync(tenant, cancellationToken);

            var (refreshToken, _) = CreateRefreshToken(user.Id, now, out var refreshEntity);
            await _refreshTokens.AddAsync(refreshEntity, cancellationToken);

            try
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (UniqueConstraintViolationException)
            {
                // Concurrent registration with the same TenantCode passed the
                // ExistsByCodeAsync check; the unique index is the final guard.
                return IdentityErrors.DuplicateTenantCode;
            }

            return CreateAuthResponse(user, refreshToken);
        }

        private async Task<Result<AuthResponse>> RegisterTenantUserAsync(
            Tenant tenant,
            string fullName,
            string email,
            string password,
            DateTime now,
            CancellationToken cancellationToken)
        {
            if (!tenant.IsActive)
            {
                return IdentityErrors.TenantInactive;
            }

            if (await _users.GetByTenantCodeAndEmailAsync(
                    tenant.TenantCode, email, cancellationToken) is not null)
            {
                return IdentityErrors.DuplicateEmail;
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                TenantId = tenant.Id,
                Tenant = tenant,
                FullName = fullName,
                Email = email,
                PasswordHash = _passwordHasher.HashPassword(password),
                IsActive = true,
                IsTenantAdmin = false,
                CreatedAtUtc = now
            };

            await _users.AddAsync(user, cancellationToken);

            var (refreshToken, _) = CreateRefreshToken(user.Id, now, out var refreshEntity);
            await _refreshTokens.AddAsync(refreshEntity, cancellationToken);

            try
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (UniqueConstraintViolationException)
            {
                return IdentityErrors.DuplicateEmail;
            }

            return CreateAuthResponse(user, refreshToken);
        }

        public async Task<Result<AuthResponse>> LoginAsync(
            LoginRequest request,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.TenantCode) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return IdentityErrors.InvalidCredentials;
            }

            var tenantCode = NormalizeTenantCode(request.TenantCode);
            var email = NormalizeEmail(request.Email);

            var user = await _users.GetByTenantCodeAndEmailAsync(
                tenantCode,
                email,
                cancellationToken);

            if (user is null ||
                !user.IsActive ||
                !user.Tenant.IsActive ||
                !_passwordHasher.VerifyPassword(
                    request.Password,
                    user.PasswordHash))
            {
                return IdentityErrors.InvalidCredentials;
            }

            var now = DateTime.UtcNow;
            var (refreshToken, _) = CreateRefreshToken(user.Id, now, out var refreshEntity);

            await _refreshTokens.AddAsync(refreshEntity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return CreateAuthResponse(user, refreshToken);
        }

        public async Task<Result<AuthResponse>> RefreshTokenAsync(
            RefreshTokenRequest request,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                return IdentityErrors.InvalidRefreshToken;
            }

            var tokenHash = _refreshGenerator.HashToken(request.RefreshToken);

            var storedToken = await _refreshTokens.GetByHashAsync(
                tokenHash,
                cancellationToken);

            if (storedToken is null)
            {
                return IdentityErrors.InvalidRefreshToken;
            }

            var now = DateTime.UtcNow;

            if (storedToken.RevokedAtUtc.HasValue)
            {
                // A rotated token is being reused: treat as theft and revoke the whole token family.
                if (storedToken.ReplacedByTokenHash is not null)
                {
                    await _refreshTokens.RevokeAllActiveForUserAsync(
                        storedToken.UserId,
                        now,
                        cancellationToken);
                }

                return IdentityErrors.InvalidRefreshToken;
            }

            if (storedToken.ExpiresAtUtc <= now ||
                !storedToken.User.IsActive ||
                !storedToken.User.Tenant.IsActive)
            {
                return IdentityErrors.InvalidRefreshToken;
            }

            var user = storedToken.User;

            return await _unitOfWork.ExecuteInTransactionAsync<AuthResponse>(async ct =>
            {
                var (replacement, replacementHash) = CreateRefreshToken(user.Id, now, out var replacementEntity);

                // Conditional update guarantees that only one concurrent request can rotate this token.
                var revoked = await _refreshTokens.TryRevokeAsync(
                    storedToken.Id,
                    replacementHash,
                    now,
                    ct);

                if (!revoked)
                {
                    return IdentityErrors.InvalidRefreshToken;
                }

                await _refreshTokens.AddAsync(replacementEntity, ct);
                await _unitOfWork.SaveChangesAsync(ct);

                return CreateAuthResponse(user, replacement);
            }, cancellationToken);
        }

        private (string Token, string Hash) CreateRefreshToken(
            Guid userId,
            DateTime now,
            out RefreshToken entity)
        {
            var token = _refreshGenerator.GenerateToken();
            var hash = _refreshGenerator.HashToken(token);

            entity = new RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                TokenHash = hash,
                CreatedAtUtc = now,
                ExpiresAtUtc = now.AddDays(_jwtOptions.RefreshTokenExpirationDays)
            };

            return (token, hash);
        }

        private AuthResponse CreateAuthResponse(User user, string refreshToken)
        {
            var (accessToken, expiresAt) =
                _jwtGenerator.GenerateAccessToken(user);

            return new AuthResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                AccessTokenExpiresAtUtc = expiresAt
            };
        }

        private static string NormalizeTenantCode(string tenantCode)
        {
            return tenantCode.Trim().ToUpperInvariant();
        }

        private static string NormalizeEmail(string email)
        {
            return email.Trim().ToLowerInvariant();
        }
    }
}
