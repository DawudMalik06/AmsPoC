using Ams.Modules.AuthenticationAndUserManagement.Application.Ports;
using Ams.Modules.AuthenticationAndUserManagement.Application.UseCases;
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
}