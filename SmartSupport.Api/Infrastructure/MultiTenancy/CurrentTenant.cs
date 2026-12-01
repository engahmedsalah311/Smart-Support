using SmartSupport.BuildingBlocks.MultiTenancy;
using SmartSupport.BuildingBlocks.Security;
using System.Security.Claims;

namespace SmartSupport.Api.Infrastructure.MultiTenancy;

/// <summary>
/// Resolves tenant and user identity only from the authenticated, signature-validated JWT principal.
/// Registered as scoped, so it never leaks between requests.
/// </summary>
public sealed class CurrentTenant : ICurrentTenant
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentTenant(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? Principal => _httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated =>
        Principal?.Identity?.IsAuthenticated == true &&
        TryGetGuid(SmartSupportClaimTypes.TenantId, out _) &&
        TryGetGuid(SmartSupportClaimTypes.UserId, out _);

    public Guid TenantId => GetRequiredGuid(SmartSupportClaimTypes.TenantId);

    public Guid UserId => GetRequiredGuid(SmartSupportClaimTypes.UserId);

    public bool IsTenantAdmin =>
        Principal?.Identity?.IsAuthenticated == true &&
        string.Equals(
            Principal.FindFirstValue(SmartSupportClaimTypes.IsTenantAdmin),
            "true",
            StringComparison.OrdinalIgnoreCase);

    private Guid GetRequiredGuid(string claimType)
    {
        if (Principal?.Identity?.IsAuthenticated != true ||
            !TryGetGuid(claimType, out var value))
        {
            throw new UnauthorizedAccessException(
                $"Authenticated claim '{claimType}' is missing or invalid.");
        }

        return value;
    }

    private bool TryGetGuid(string claimType, out Guid value)
    {
        value = Guid.Empty;
        var raw = Principal?.FindFirstValue(claimType);
        return Guid.TryParse(raw, out value) && value != Guid.Empty;
    }
}
