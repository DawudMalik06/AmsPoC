using System.Security.Claims;
using Ams.Contracts.Academic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ams.Modules.AcademicStructureAndSync.Presentation;

[ApiController]
[Route("api/academic")]
public sealed class AcademicController : ControllerBase {
    private readonly IAcademicStructureQuery _query;

    public AcademicController(IAcademicStructureQuery query) {
        _query = query;
    }

    [Authorize(Roles = "Tutor")]  //jwt check
    [HttpGet("tutor/sessions")]
    public async Task<IActionResult> GetTutorSessions() {
        var tutorId = GetUniversityId();
        var sessions = await _query.GetTutorSessionsAsync(tutorId);
        return Ok(sessions);
    }

    [Authorize(Roles = "ModuleLeader")]
    [HttpGet("leader/modules")]
    public async Task<IActionResult> GetLeaderModules() {
        var leaderId = GetUniversityId();
        var modules = await _query.GetLeaderModulesAsync(leaderId);
        return Ok(modules);
    }

    private string GetUniversityId() {
        var universityId = User.FindFirstValue("university_id");
        if (string.IsNullOrWhiteSpace(universityId)) {
            throw new UnauthorizedAccessException("Missing university ID claim.");
        }

        return universityId;
    }
}