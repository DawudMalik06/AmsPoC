namespace Ams.Modules.AcademicStructureAndSync.Domain;

internal sealed class TeachingGroup {
    public Guid TeachingGroupId { get; init; }
    public Guid ModuleOccurrenceId { get; init; }
    public string GroupName { get; init; } = string.Empty;
}