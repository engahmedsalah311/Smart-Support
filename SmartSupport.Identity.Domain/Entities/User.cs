namespace SmartSupport.Identity.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }

        public Guid TenantId { get; set; }

        public string Email { get; set; } = null!;

        public string PasswordHash { get; set; } = null!;

        public string FullName { get; set; } = null!;

        public bool IsActive { get; set; }

        public bool IsTenantAdmin { get; set; }

        public DateTime CreatedAtUtc { get; set; }

        public Tenant Tenant { get; set; } = null!;

        public ICollection<RefreshToken> RefreshTokens { get; set; }
            = new List<RefreshToken>();
    }
}
