using System.Security.Claims;
using Ams.Modules.ReportingAndAnalytics.Application.Dtos;
using Ams.Modules.ReportingAndAnalytics.Application.Ports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ams.Modules.ReportingAndAnalytics.Presentation;

[ApiController]
[Route("api/reports")]
[Authorize(Roles = "ModuleLeader")]
public sealed class ReportsController : ControllerBase {
    private readonly IGenerateModuleReportUseCase _useCase;

    public ReportsController(IGenerateModuleReportUseCase useCase) {
        _useCase = useCase;
    }

    //no json body
    [HttpGet("modules/{moduleOccurrenceId:guid}")]
    public async Task<IActionResult> GetModuleReport(Guid moduleOccurrenceId, [FromQuery] ReportQueryRequest request) {
        var leaderId = User.FindFirstValue("university_id");
        if (string.IsNullOrWhiteSpace(leaderId)) {
            throw new UnauthorizedAccessException("Missing required 'university_id' claim.");
        }

        var query = new ReportQuery(
            moduleOccurrenceId,
            leaderId,
            request.StudentSearch,
            request.TeachingGroupId,
            request.FromDate,
            request.ToDate,
            request.ComplianceStatus,
            request.EscalationStatus
        );

        var report = await _useCase.ExecuteAsync(query);
        return Ok(report);
    }
}