using SmartSupport.BuildingBlocks.Results;

namespace SmartSupport.Identity.Application.Errors
{
    public static class IdentityErrors
    {
        public static readonly Error RegistrationFieldsRequired = Error.Validation(
            "Identity.RegistrationFieldsRequired",
            "CompanyName, TenantCode, FullName, Email and Password are required.");

        public static readonly Error WeakPassword = Error.Validation(
            "Identity.WeakPassword",
            "Password must be at least 8 characters long.");

        public static readonly Error DuplicateTenantCode = Error.Conflict(
            "Identity.DuplicateTenantCode",
            "Tenant code already exists.");

        public static readonly Error DuplicateEmail = Error.Conflict(
            "Identity.DuplicateEmail",
            "A user with this email already exists in this tenant.");

        public static readonly Error TenantInactive = Error.Conflict(
            "Identity.TenantInactive",
            "This tenant is inactive.");

        public static readonly Error InvalidCredentials = Error.Unauthorized(
            "Identity.InvalidCredentials",
            "Invalid tenant code, email or password.");

        public static readonly Error InvalidRefreshToken = Error.Unauthorized(
            "Identity.InvalidRefreshToken",
            "Invalid or expired refresh token.");
    }
}
