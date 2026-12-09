namespace Ams.Contracts.Academic;

public sealed record SessionDto(
    Guid SessionId,
    Guid ModuleOccurrenceId,
    string ModuleCode,
    string ModuleTitle,
    Guid? TeachingGroupId,
    string? GroupName,
    string TutorUniversityId,
    string SessionTitle,
    string SessionType,
    short TeachingWeek,
    DateTimeOffset StartTime,
    DateTimeOffset EndTime,
    bool IsCompleted
);

public sealed record ModuleDto(
    Guid ModuleOccurrenceId,
    string ModuleCode,
    string ModuleTitle,
    string AcademicYear,
    string Semester,
    string ModuleLeaderUniversityId
);

public sealed record CohortGroupDto(
    Guid TeachingGroupId,
    string GroupName
);

public sealed record CohortStudentDto(
    Guid StudentId,
    string UniversityId,
    string FullName,
    string Email,
    Guid? TeachingGroupId,
    string? GroupName
);

public sealed record ModuleCohortDto(
    Guid ModuleOccurrenceId,
    string ModuleCode,
    string ModuleTitle,
    string AcademicYear,
    string Semester,
    string ModuleLeaderUniversityId,
    List<CohortGroupDto> TeachingGroups,
    List<CohortStudentDto> Students,
    List<SessionDto> Sessions
);