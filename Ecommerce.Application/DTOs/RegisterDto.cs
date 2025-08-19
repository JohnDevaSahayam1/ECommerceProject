using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.DTOs
{
    public class RegisterDto
    {
        [Required, MinLength(3)]
        public string Username { get; set; } = "";

        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required, MinLength(6)]
        public string Password { get; set; } = "";

        [Required, MinLength(2)]
        public string FullName { get; set; } = "";

        // "Admin" or "Customer" (default Customer)
        public string Role { get; set; } = "Customer";
        public string? IpAddress { get; set; }
    }
}
