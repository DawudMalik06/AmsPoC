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

//no shared constants class for ReasonCategory
//other modules don't branch on it unlike Prev/NewStatus
//validation stays inside AttendanceManagement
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