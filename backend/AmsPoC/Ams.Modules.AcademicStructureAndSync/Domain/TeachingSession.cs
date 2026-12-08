namespace Ams.Modules.AcademicStructureAndSync.Domain;

internal sealed class TeachingSession {
    public Guid SessionId { get; init; }
    public Guid ModuleOccurrenceId { get; init; }
    public Guid? TeachingGroupId { get; init; }
    public string TutorUniversityId { get; init; } = string.Empty;
    public string SessionTitle { get; init; } = string.Empty;
    public string SessionType { get; init; } = string.Empty;
    public short TeachingWeek { get; init; }
    public DateTimeOffset StartTime { get; init; }
    public DateTimeOffset EndTime { get; init; }
    public bool IsCompleted { get; init; }
}