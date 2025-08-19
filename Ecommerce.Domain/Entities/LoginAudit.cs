using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Domain.Entities
{
    public class LoginAudit
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid? UserId { get; set; }
        public User? User { get; set; }
        public DateTime LoggedInAtUtc { get; set; } = DateTime.UtcNow;
        public string? IpAddress { get; set; }
        public bool Success { get; set; }
    }
}
