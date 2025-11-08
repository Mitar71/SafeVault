using System.ComponentModel.DataAnnotations;

namespace SafeVault.Models
{
    public class UserCredentialDto
    {
        [Required]
        [StringLength(100, MinimumLength = 5)]
        public string? Username { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 8)]
        public string? Password { get; set; }
    }
}
