using Ams.Modules.AuthenticationAndUserManagement.Domain;
using Microsoft.EntityFrameworkCore;

namespace Ams.Modules.AuthenticationAndUserManagement.Infrastructure.Persistence;

internal sealed class AuthDbContext : DbContext {
    public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options) {}

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        modelBuilder.HasDefaultSchema("auth");

        modelBuilder.Entity<User>(entity => {
            entity.ToTable("users", "auth", table => {
                table.HasCheckConstraint("check_users_role_name", "role_name IN ('Tutor', 'ModuleLeader')");
            });

            entity.HasKey(u => u.UserId);
            entity.Property(u => u.UserId).HasColumnName("user_id").ValueGeneratedNever();
            entity.Property(u => u.UniversityId).HasColumnName("university_id").HasMaxLength(20).IsRequired();
            entity.Property(u => u.Email).HasColumnName("email").HasMaxLength(255).IsRequired();
            entity.Property(u => u.FullName).HasColumnName("full_name").HasMaxLength(120).IsRequired();
            entity.Property(u => u.RoleName).HasColumnName("role_name").HasMaxLength(50).IsRequired();
            entity.Property(u => u.PasswordHash).HasColumnName("password_hash").HasColumnType("text").IsRequired();
            entity.HasIndex(u => u.UniversityId).IsUnique().HasDatabaseName("uq_users_university_id");
            entity.HasIndex(u => u.Email).IsUnique().HasDatabaseName("uq_users_email");
        });
    }
}