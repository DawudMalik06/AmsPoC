namespace Ams.Modules.AttendanceManagement.Application.Dtos;

public sealed record OverrideCommand(
    Guid RecordId,
    string NewStatus,
    string ReasonCategory,
    string? ReasonExplanation,
    string TutorUniversityId,
    Guid ChangedByUserId,
    string ChangedByName
);