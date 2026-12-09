using Ams.Contracts.Exceptions;

namespace Ams.Modules.AttendanceManagement.Domain;

internal sealed class AttendanceRecord {
    public Guid AttendanceRecordId { get; init; }
    public Guid SessionId { get; init; }
    public Guid StudentId { get; init; }
    public Guid ModuleOccurrenceId { get; init; }
    public AttendanceStatus Status { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public AttendanceRecord(Guid attendanceRecordId, Guid sessionId, Guid studentId, Guid moduleOccurrenceId, AttendanceStatus status, DateTimeOffset updatedAt) {
        AttendanceRecordId = attendanceRecordId;
        SessionId = sessionId;
        StudentId = studentId;
        ModuleOccurrenceId = moduleOccurrenceId;
        Status = status;
        UpdatedAt = updatedAt;
    }
    
    public AttendanceAuditLog ApplyOverride(OverrideDetails details) {
        ArgumentNullException.ThrowIfNull(details);

        //BR16
        if (!Enum.IsDefined(details.NewStatus)) {
            throw new DomainValidationException("Invalid attendance status.");
        }

        //BR20
        if (details.IsSessionCompleted && details.NewStatus == AttendanceStatus.NotRecorded) {
            throw new DomainValidationException("Completed sessions cannot be set to NotRecorded.");
        }

        //FR05 / US005: prevent overrides that don't change the attendance status (BR21, US027).
        if (details.NewStatus == Status) {
            throw new DomainValidationException("New status must be different from the current status.");
        }

        //BR21
        if (!Enum.IsDefined(details.ReasonCategory)) {
            throw new DomainValidationException("Invalid override reason category.");
        }

        var trimmedExplanation = string.IsNullOrWhiteSpace(details.ReasonExplanation) ? null : details.ReasonExplanation.Trim();

        //BR21
        if (details.ReasonCategory == OverrideReasonCategory.Other && trimmedExplanation is null) {
            throw new DomainValidationException("An explanation is required when the correction reason is 'Other'.");
        }

        //BR21
        if (details.ChangedByUserId == Guid.Empty || string.IsNullOrWhiteSpace(details.ChangedByName)) {
            throw new DomainValidationException("Valid staff identity is required to record an override.");
        }

        var previousStatus = Status;
        Status = details.NewStatus;
        var now = DateTimeOffset.UtcNow;
        UpdatedAt = now;

        return new AttendanceAuditLog {
            AuditLogId = Guid.NewGuid(),
            AttendanceRecordId = AttendanceRecordId,
            PreviousStatus = previousStatus,
            NewStatus = details.NewStatus,
            ReasonCategory = details.ReasonCategory,
            ReasonExplanation = trimmedExplanation,
            ChangedByUserId = details.ChangedByUserId,
            ChangedByName = details.ChangedByName.Trim(),
            ChangedAt = now
        };
    }
}