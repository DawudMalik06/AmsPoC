namespace Ams.Modules.AttendanceManagement.Domain;

internal sealed class AttendanceAuditLog {
    public required Guid AuditLogId { get; init; }
    public required Guid AttendanceRecordId { get; init; }
    public required AttendanceStatus PreviousStatus { get; init; }
    public required AttendanceStatus NewStatus { get; init; }
    public required OverrideReasonCategory ReasonCategory { get; init; }
    public string? ReasonExplanation { get; init; }
    public required Guid ChangedByUserId { get; init; }
    public required string ChangedByName { get; init; }
    public required DateTimeOffset ChangedAt { get; init; }
}