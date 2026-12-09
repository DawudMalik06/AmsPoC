using System.Security.Claims;
using Ams.Contracts.Attendance;
using Ams.Modules.AttendanceManagement.Application.Dtos;
using Ams.Modules.AttendanceManagement.Application.Ports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ams.Modules.AttendanceManagement.Presentation;

[ApiController]
[Route("api/attendance")]
[Authorize(Roles = "Tutor")]
public sealed class AttendanceController : ControllerBase {
    private readonly IOverrideAttendanceUseCase _overrideUseCase;
    private readonly IAttendanceQuery _query;

    public AttendanceController(IOverrideAttendanceUseCase overrideUseCase, IAttendanceQuery query) {
        _overrideUseCase = overrideUseCase;
        _query = query;
    }

    [HttpGet("sessions/{sessionId:guid}/register")]
    public async Task<IActionResult> GetRegister(Guid sessionId) {
        var tutorId = GetRequiredClaim("university_id");
        var register = await _query.GetRegisterAsync(sessionId, tutorId);
        return Ok(register);
    }

    [HttpPut("records/{recordId:guid}/override")]
    public async Task<IActionResult> Override(Guid recordId, [FromBody] OverrideRequest request) {
        var userIdRaw = GetRequiredClaim(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdRaw, out var userId)) {
            throw new UnauthorizedAccessException("Invalid user ID claim.");
        }

        var command = new OverrideCommand(
            recordId,
            request.NewStatus,
            request.ReasonCategory,
            request.ReasonExplanation,
            GetRequiredClaim("university_id"),
            userId,
            GetRequiredClaim(ClaimTypes.Name)
        );

        var updated = await _overrideUseCase.ExecuteAsync(command);
        return Ok(updated);
    }

    [HttpGet("records/{recordId:guid}/history")]
    public async Task<IActionResult> GetHistory(Guid recordId) {
        var tutorId = GetRequiredClaim("university_id");
        var history = await _query.GetHistoryAsync(recordId, tutorId);
        return Ok(history);
    }

    private string GetRequiredClaim(string claimType) {
        var value = User.FindFirstValue(claimType);
        if (string.IsNullOrWhiteSpace(value)) {
            throw new UnauthorizedAccessException($"Missing required '{claimType}' claim.");
        }

        return value;
    }
}