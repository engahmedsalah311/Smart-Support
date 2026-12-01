namespace SmartSupport.BuildingBlocks.MultiTenancy;

/// <summary>
/// Request-scoped tenant and user context resolved exclusively from validated JWT claims.
/// </summary>
public interface ICurrentTenant
{
    bool IsAuthenticated { get; }
    Guid TenantId { get; }
    Guid UserId { get; }
    bool IsTenantAdmin { get; }
}
