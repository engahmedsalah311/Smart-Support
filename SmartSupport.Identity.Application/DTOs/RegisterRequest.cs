using System.ComponentModel.DataAnnotations;

namespace SmartSupport.Identity.Application.DTOs
{
    public class RegisterRequest
    {
        [Required, MaxLength(200)]
        public string FullName { get; set; } = null!;

        [Required, EmailAddress, MaxLength(256)]
        public string Email { get; set; } = null!;

        [Required, MinLength(8), MaxLength(128)]
        public string Password { get; set; } = null!;

        [Required, MaxLength(200)]
        public string CompanyName { get; set; } = null!;

        [Required, MaxLength(50)]
        [RegularExpression("^[A-Za-z0-9_-]+$", ErrorMessage = "TenantCode may contain only letters, digits, '-' and '_'.")]
        public string TenantCode { get; set; } = null!;
    }
}
