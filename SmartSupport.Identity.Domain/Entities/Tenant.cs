namespace SmartSupport.Identity.Domain.Entities
{
    public class Tenant
    {
        public Guid Id { get; set; }


        public string Name { get; set; } = null!;
        public string TenantCode { get; set; } = null!;
        public string LogoURL { get; set; } = null!;

        public bool IsActive { get; set; }

        public DateTime CreatedAtUtc { get; set; }

        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
