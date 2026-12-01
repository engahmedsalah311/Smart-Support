namespace SmartSupport.BuildingBlocks.Security;

public static class SmartSupportClaimTypes
{
    public const string UserId = "sub";
    public const string Email = "email";
    public const string Name = "name";
    public const string TenantId = "tenant_id";
    public const string IsTenantAdmin = "is_tenant_admin";
}

public static class SmartSupportPolicies
{
    public const string TenantUser = "TenantUser";
    public const string TenantAdmin = "TenantAdmin";
}
