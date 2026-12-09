namespace Ams.Modules.AttendanceManagement.Application.Dtos;

//only includes fields supplied by the SPA
//JWT claims are added separately by the backend
public sealed record OverrideRequest(
    string NewStatus,
    string ReasonCategory,
    string? ReasonExplanation
);