using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users => Set<User>();
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<User>(e =>
            {
                e.ToTable("Users");
                e.HasKey(x => x.id);
                e.Property(x=>x.id).ValueGeneratedOnAdd();
                e.Property(x => x.name).IsRequired().HasMaxLength(100);
                e.Property(x => x.email).IsRequired().HasMaxLength(255);
                e.Property(x => x.password_hash).IsRequired().HasMaxLength(500);
                e.HasIndex(x => x.email).IsUnique();
            });
        }
    }
}
