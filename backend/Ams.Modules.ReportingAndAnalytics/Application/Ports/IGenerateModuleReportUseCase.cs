using Ams.Modules.ReportingAndAnalytics.Application.Dtos;

namespace Ams.Modules.ReportingAndAnalytics.Application.Ports;

public interface IGenerateModuleReportUseCase {
    Task<ModuleReportDto> ExecuteAsync(ReportQuery query);
}