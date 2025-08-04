using Microsoft.EntityFrameworkCore;
using AvukatApi.Models;

namespace AvukatApi.Data
{
    public class AvukatDbContext : DbContext
    {
        public AvukatDbContext(DbContextOptions<AvukatDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User entity konfigürasyonu
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.AdSoyad)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.HasIndex(e => e.Email)
                    .IsUnique();

                entity.Property(e => e.PasswordHash)
                    .IsRequired();

                entity.Property(e => e.UserRoleId)
                    .IsRequired();

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true);

                // UserRole ile ilişki
                entity.HasOne(e => e.UserRole)
                    .WithMany(ur => ur.Users)
                    .HasForeignKey(e => e.UserRoleId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // UserRole entity konfigürasyonu
            modelBuilder.Entity<UserRole>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Description)
                    .HasMaxLength(200);

                entity.HasIndex(e => e.Name)
                    .IsUnique();

                // Seed data
                entity.HasData(
                    new UserRole { Id = 1, Name = "Avukat", Description = "Tam yetkili avukat" },
                    new UserRole { Id = 2, Name = "StajyerAvukat", Description = "Stajyer avukat" },
                    new UserRole { Id = 3, Name = "OfisAsistani", Description = "Ofis asistanı" },
                    new UserRole { Id = 4, Name = "MuhasebePersoneli", Description = "Muhasebe personeli" },
                    new UserRole { Id = 5, Name = "SadeceGoruntuleme", Description = "Sadece görüntüleme yetkisi" },
                    new UserRole { Id = 6, Name = "Mudur", Description = "Müdür" }
                );
            });

            // Seed data manuel olarak eklenmesi için AuthService'te bir metod olacak
        }
    }
}
