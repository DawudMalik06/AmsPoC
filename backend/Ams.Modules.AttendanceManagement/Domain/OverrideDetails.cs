namespace Ams.Modules.AttendanceManagement.Domain;

//groups validated inputs needed to apply an attendance override.
internal sealed record OverrideDetails(
    AttendanceStatus NewStatus,
    OverrideReasonCategory ReasonCategory,
    string? ReasonExplanation,
    Guid ChangedByUserId,
    string ChangedByName,
    bool IsSessionCompleted
);