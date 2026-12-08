namespace Ams.Modules.AcademicStructureAndSync.Domain;

internal sealed class ModuleOccurrence {
    public Guid ModuleOccurrenceId { get; init; }
    public string ModuleCode { get; init; } = string.Empty;
    public string ModuleTitle { get; init; } = string.Empty;
    public string AcademicYear { get; init; } = string.Empty;
    public string Semester { get; init; } = string.Empty;
    public string ModuleLeaderUniversityId { get; init; } = string.Empty;
}