namespace Ams.Modules.AcademicStructureAndSync.Domain;

internal sealed class Student {
    public Guid StudentId { get; init; }
    public string UniversityId { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
}