using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using UserManagementApi.Models;

namespace UserManagementApi.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
    public DbSet<Profile> Profiles { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(user => user.Id);  
                
                entity.Property(user => user.Name)
                    .HasMaxLength(100)
                    .IsRequired();
                
                entity.Property(user => user.Email)
                    .HasMaxLength(100)
                    .IsRequired();
                entity.HasIndex(user => user.Email)
                    .IsUnique();
                
                entity.Property(user => user.Address)
                    .HasMaxLength(100)
                    .IsRequired();
            });

            modelBuilder.Entity<Profile>(entity =>
            {
                entity.HasKey(p => p.Id);

                entity.Property(p => p.Bio)
                    .HasMaxLength(500);

                entity.Property(p => p.AvatarUrl)
                    .HasMaxLength(200);

                
                entity.HasOne(p => p.User)
                    .WithOne(u => u.Profile)
                    .HasForeignKey<Profile>(p => p.UserId)
                    .IsRequired();
            });
        }
    }
}