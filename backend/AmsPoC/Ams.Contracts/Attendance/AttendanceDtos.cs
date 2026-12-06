namespace Ams.Contracts.Attendance;

public sealed record AttendanceRecordDto(
    Guid AttendanceRecordId,
    Guid SessionId,
    Guid StudentId,
    Guid ModuleOccurrenceId,
    string Status,
    DateTimeOffset UpdatedAt
);

public sealed record SessionRegisterItemDto(
    Guid AttendanceRecordId,
    Guid StudentId,
    string StudentUniversityId,
    string StudentFullName,
    string Status,
    DateTimeOffset UpdatedAt
);

public sealed record SessionRegisterDto(
    Guid SessionId,
    Guid ModuleOccurrenceId,
    string ModuleCode,
    string SessionTitle,
    string? GroupName,
    short TeachingWeek,
    DateTimeOffset StartTime,
    DateTimeOffset EndTime,
    List<SessionRegisterItemDto> Records
);

//ReasonCategory isnt exposed outside module, its statusvalues not needed (enum enforced in module)
public sealed record AuditLogDto(
    Guid AuditLogId,
    Guid AttendanceRecordId,
    string PreviousStatus,
    string NewStatus,
    string ReasonCategory,
    string? ReasonExplanation,
    Guid ChangedByUserId,
    string ChangedByName,
    DateTimeOffset ChangedAt
);