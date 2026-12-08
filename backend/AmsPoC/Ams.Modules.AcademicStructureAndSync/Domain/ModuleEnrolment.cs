namespace Ams.Modules.AcademicStructureAndSync.Domain;

internal sealed class ModuleEnrolment {
    public Guid EnrolmentId { get; init; }
    public Guid ModuleOccurrenceId { get; init; }
    public Guid StudentId { get; init; }
    public Guid? TeachingGroupId { get; init; }
}