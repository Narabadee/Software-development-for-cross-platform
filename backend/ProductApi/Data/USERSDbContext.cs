using Microsoft.EntityFrameworkCore;
using ProductApi.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace ProductApi.Data
{
    public class USERSDbContext : DbContext
    {
        public USERSDbContext(DbContextOptions<USERSDbContext> options) : base(options)
        {
        }

        public DbSet<USERS> Users => Set<USERS>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<USERS>(entity =>
            {
                entity.ToTable("USERS");
                entity.HasKey(u => u.user_id);
                entity.Property(u => u.username).IsRequired().HasMaxLength(50);
                entity.Property(u => u.role).IsRequired().HasMaxLength(50);
                entity.Property(u => u.full_name).IsRequired().HasMaxLength(50);
                entity.Property(u => u.email).IsRequired().HasMaxLength(50);
                entity.Property(u => u.phone).IsRequired().HasMaxLength(10);
            });
        }
    }
}