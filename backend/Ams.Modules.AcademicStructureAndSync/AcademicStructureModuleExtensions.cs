using Ams.Contracts.Academic;
using Ams.Modules.AcademicStructureAndSync.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Ams.Modules.AcademicStructureAndSync;

public static class AcademicStructureModuleExtensions {
    public static IServiceCollection AddAcademicStructureModule(this IServiceCollection services, IConfiguration configuration) {
        services.AddDbContext<AcademicDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"),
            npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", "academic")));

        services.AddScoped<IAcademicStructureQuery, EfAcademicStructureQuery>();

        return services;
    }
}