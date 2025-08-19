using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ecommerce.Domain.Enums;

namespace Ecommerce.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        // Encrypted fields (AES)
        public string EmailEncrypted { get; set; } = string.Empty;
        public string FullNameEncrypted { get; set; } = string.Empty;

        // Unique username kept in clear for login
        public string Username { get; set; } = string.Empty;

        // Password (PBKDF2)
        public byte[] PasswordHash { get; set; } = Array.Empty<byte>();
        public byte[] PasswordSalt { get; set; } = Array.Empty<byte>();

        public UserRole Role { get; set; } = UserRole.Customer;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        // convenience
        public ICollection<LoginAudit> Logins { get; set; } = new List<LoginAudit>();
        public Registration? Registration { get; set; }
    }
}
