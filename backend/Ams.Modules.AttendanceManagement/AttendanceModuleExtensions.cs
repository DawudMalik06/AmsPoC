using Ams.Contracts.Attendance;
using Ams.Modules.AttendanceManagement.Application.Ports;
using Ams.Modules.AttendanceManagement.Application.Queries;
using Ams.Modules.AttendanceManagement.Application.UseCases;
using Ams.Modules.AttendanceManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Ams.Modules.AttendanceManagement;

public static class AttendanceModuleExtensions {
    public static IServiceCollection AddAttendanceModule(this IServiceCollection services, IConfiguration configuration) {
        services.AddDbContext<AttendanceDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"),
            npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", "attendance")));

        services.AddScoped<IAttendanceRepository, EfAttendanceRepository>();
        services.AddScoped<IOverrideAttendanceUseCase, OverrideAttendanceUseCase>();
        services.AddScoped<IAttendanceQuery, AttendanceQueries>();

        return services;
    }
}