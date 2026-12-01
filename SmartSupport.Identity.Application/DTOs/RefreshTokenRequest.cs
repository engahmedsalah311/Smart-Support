using System.ComponentModel.DataAnnotations;

namespace SmartSupport.Identity.Application.DTOs
{
    public class RefreshTokenRequest
    {
        [Required, MaxLength(512)]
        public string RefreshToken { get; set; } = null!;
    }
}
