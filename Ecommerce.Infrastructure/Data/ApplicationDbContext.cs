using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Registration> Registrations => Set<Registration>();
        public DbSet<LoginAudit> LoginAudits => Set<LoginAudit>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);

            b.Entity<User>(e =>
            {
                e.ToTable("Users");
                e.HasIndex(x => x.Username).IsUnique();
                e.Property(x => x.Username).HasMaxLength(64).IsRequired();
                e.Property(x => x.EmailEncrypted).IsRequired();
                e.Property(x => x.FullNameEncrypted).IsRequired();
                e.Property(x => x.Role).IsRequired();
            });

            b.Entity<Registration>(e =>
            {
                e.ToTable("Registrations");
                e.HasOne(x => x.User).WithOne(u => u.Registration).HasForeignKey<Registration>(x => x.UserId);
            });

            b.Entity<LoginAudit>(e =>
            {
                e.ToTable("LoginAudits");
                e.HasOne(x => x.User).WithMany(u => u.Logins).HasForeignKey(x => x.UserId);
            });
        }
    }
}
