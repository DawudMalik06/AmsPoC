using Ams.Modules.AuthenticationAndUserManagement.Application.Ports;
using Ams.Modules.AuthenticationAndUserManagement.Application.UseCases;
using Ams.Modules.AuthenticationAndUserManagement.Domain;
using Ams.Modules.AuthenticationAndUserManagement.Infrastructure.Persistence;
using Ams.Modules.AuthenticationAndUserManagement.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Ams.Modules.AuthenticationAndUserManagement;

/* 
 * keeps module specific DI wiring encapsulated
 * rather than cluttering Ams.Api/Program.cs/leaking internal adapters
*/ 
public static class AuthenticationModuleExtensions {
    public static IServiceCollection AddAuthenticationModule(this IServiceCollection services, IConfiguration configuration) {
        services.AddOptions<JwtOptions>().Bind(configuration.GetSection(JwtOptions.SectionName)).Validate(
            o => !string.IsNullOrWhiteSpace(o.SecretKey)
                && o.SecretKey.Length >= 32
                && !string.IsNullOrWhiteSpace(o.Issuer)
                && !string.IsNullOrWhiteSpace(o.Audience)
                && o.ExpiryMinutes is >= 1 and <= 120,
            "Invalid JWT configuration. Check SecretKey, Issuer, Audience and ExpiryMinutes.").ValidateOnStart(); //internal validation (not users)

        services.AddDbContext<AuthDbContext>(options => 
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"),
            npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", "auth"))); //isolate migrations table instead of sharing public schema across modules

        services.AddScoped<IUserRepository, EfUserRepository>();
        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<ILoginUseCase, LoginUseCase>();

        return services;
    }

    public static async Task InitialiseAuthenticationModuleAsync(this IServiceProvider services) {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
        await db.Database.MigrateAsync();   //any updates

        if (await db.Users.AnyAsync()) {    //skips if already populated
            return;
        }

        var passwordHash = BCrypt.Net.BCrypt.HashPassword("Password123!");

        db.Users.AddRange(
            new User {
                UserId = Guid.Parse("11111111-1111-1111-1111-111111111101"),
                UniversityId = "T001",
                Email = "j.stones@uni.ac.uk",
                FullName = "Dr J. Stones",
                RoleName = "Tutor",
                PasswordHash = passwordHash
            },
            new User {
                UserId = Guid.Parse("11111111-1111-1111-1111-111111111102"),
                UniversityId = "T002",
                Email = "c.ronaldo@uni.ac.uk",
                FullName = "Dr C. Ronaldo",
                RoleName = "Tutor",
                PasswordHash = passwordHash
            },
            new User {
                UserId = Guid.Parse("11111111-1111-1111-1111-111111111103"),
                UniversityId = "ML001",
                Email = "a.smith@uni.ac.uk",
                FullName = "Prof A. Smith",
                RoleName = "ModuleLeader",
                PasswordHash = passwordHash
            },
            new User {
                UserId = Guid.Parse("11111111-1111-1111-1111-111111111104"),
                UniversityId = "ML002",
                Email = "m.khan@uni.ac.uk",
                FullName = "Prof M. Khan",
                RoleName = "ModuleLeader",
                PasswordHash = passwordHash
            }
        );

        await db.SaveChangesAsync();
    }
}