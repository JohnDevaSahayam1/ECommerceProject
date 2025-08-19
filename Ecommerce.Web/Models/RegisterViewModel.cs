using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Web.Models
{
    public class RegisterViewModel
    {
        [Required, MinLength(3)]
        public string Username { get; set; } = "";

        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required, MinLength(6)]
        public string Password { get; set; } = "";

        [Required, MinLength(2)]
        public string FullName { get; set; } = "";

        [Required]
        public string Role { get; set; } = "Customer";
    }
}
