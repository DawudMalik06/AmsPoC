using Ams.Modules.ReportingAndAnalytics.Application.Ports;
using Ams.Modules.ReportingAndAnalytics.Application.UseCases;
using Ams.Modules.ReportingAndAnalytics.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace Ams.Modules.ReportingAndAnalytics;

public static class ReportingModuleExtensions {
    public static IServiceCollection AddReportingModule(this IServiceCollection services) {
        //strategy implementations are injected through IEnumerable->list
        services.AddScoped<IAttendanceIndicatorStrategy, ComplianceThresholdStrategy>();
        services.AddScoped<IAttendanceIndicatorStrategy, ConsecutiveAbsenceStrategy>();
        services.AddScoped<IGenerateModuleReportUseCase, GenerateModuleReportUseCase>();

        return services;
    }
}