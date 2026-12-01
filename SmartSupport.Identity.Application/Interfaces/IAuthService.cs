using SmartSupport.BuildingBlocks.Results;
using SmartSupport.Identity.Application.DTOs;

namespace SmartSupport.Identity.Application.Interfaces
{
    public interface IAuthService
    {
        Task<Result<AuthResponse>> RegisterAsync(
            RegisterRequest request,
            CancellationToken cancellationToken = default);

        Task<Result<AuthResponse>> LoginAsync(
            LoginRequest request,
            CancellationToken cancellationToken = default);

        Task<Result<AuthResponse>> RefreshTokenAsync(
            RefreshTokenRequest request,
            CancellationToken cancellationToken = default);
    }
}
