using System.ComponentModel.DataAnnotations;

namespace SmartSupport.Identity.Application.DTOs
{
    public class LoginRequest
    {
        [Required, MaxLength(256)]
        public string Email { get; set; } = null!;

        [Required, MaxLength(128)]
        public string Password { get; set; } = null!;

        [Required, MaxLength(50)]
        public string TenantCode { get; set; } = null!;
    }
}
