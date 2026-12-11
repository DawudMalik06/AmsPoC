using Ams.Contracts.Exceptions;
using Ams.Modules.AttendanceManagement.Domain;

namespace Ams.Tests;

public sealed class AttendanceRecordTests {
    private static AttendanceRecord CreateRecord(AttendanceStatus status = AttendanceStatus.Absent) =>
        new(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            status,
            new DateTimeOffset(2026, 11, 28, 13, 0, 0, TimeSpan.Zero)
        );

    //FR05 (Happy Path), BR16, BR21
    //verifies a valid 'Other' override updates Status/UpdatedAt and returns an audit log
    //capturing: previous status, new status, timestamp, responsible user, reason category and explanation
    [Fact]
    public void ApplyOverride_ValidOtherReasonWithExplanation_UpdatesStatusAndReturnsAuditLog() {
        var record = CreateRecord(AttendanceStatus.Absent);
        var staffId = Guid.NewGuid();
        var details = new OverrideDetails(
            AttendanceStatus.Present,
            OverrideReasonCategory.Other,
            "  Card reader failed  ",
            staffId,
            "  Dr J. Stones  ",
            IsSessionCompleted: true
        );

        var before = DateTimeOffset.UtcNow;
        var log = record.ApplyOverride(details);
        var after = DateTimeOffset.UtcNow;

        Assert.Equal(AttendanceStatus.Present, record.Status);
        Assert.Equal(AttendanceStatus.Absent, log.PreviousStatus);
        Assert.Equal(AttendanceStatus.Present, log.NewStatus);
        Assert.Equal(OverrideReasonCategory.Other, log.ReasonCategory);
        Assert.Equal("Card reader failed", log.ReasonExplanation);
        Assert.Equal(staffId, log.ChangedByUserId);
        Assert.Equal("Dr J. Stones", log.ChangedByName);
        Assert.InRange(log.ChangedAt, before, after);
        Assert.Equal(record.UpdatedAt, log.ChangedAt);
    }

    //FR05 (Happy Path), BR16, BR21
    //verifies a standard reason succeeds without an explanation (optional unless 'Other' is picked)
    [Fact]
    public void ApplyOverride_StandardReasonWithoutExplanation_UpdatesStatusAndReturnsAuditLog() {
        var record = CreateRecord(AttendanceStatus.Absent);
        var staffId = Guid.NewGuid();
        var details = new OverrideDetails(
            AttendanceStatus.LateArrival,
            OverrideReasonCategory.RegistrationError,
            null,
            staffId,
            "Dr J. Stones",
            IsSessionCompleted: true
        );

        var log = record.ApplyOverride(details);

        Assert.Equal(AttendanceStatus.LateArrival, record.Status);
        Assert.Equal(AttendanceStatus.Absent, log.PreviousStatus);
        Assert.Equal(AttendanceStatus.LateArrival, log.NewStatus);
        Assert.Equal(OverrideReasonCategory.RegistrationError, log.ReasonCategory);
        Assert.Null(log.ReasonExplanation);
    }

    //FR05 (Failed Path), BR16
    //casts integer outside valid AttendanceStatus values to verify statuses outside BR16 are rejected
    [Fact]
    public void ApplyOverride_InvalidStatus_ThrowsDomainValidationException() {
        var record = CreateRecord();
        var details = new OverrideDetails(
            (AttendanceStatus)999,
            OverrideReasonCategory.RegistrationError,
            null,
            Guid.NewGuid(),
            "Dr J. Stones",
            IsSessionCompleted: true
        );

        Assert.Throws<DomainValidationException>(() => record.ApplyOverride(details));
    }

    //FR05 (Failed Path), BR21
    //casts integer outside valid OverrideReasonCategory values to verify unauthorised correction reasons are rejected
    [Fact]
    public void ApplyOverride_InvalidReasonCategory_ThrowsDomainValidationException() {
        var record = CreateRecord(AttendanceStatus.Absent);
        var details = new OverrideDetails(
            AttendanceStatus.Present,
            (OverrideReasonCategory)999,
            null,
            Guid.NewGuid(),
            "Dr J. Stones",
            IsSessionCompleted: true
        );

        Assert.Throws<DomainValidationException>(() => record.ApplyOverride(details));
    }

    //FR05 (Failed Path), BR16, BR20
    //verifies a completed session's record cannot be overridden back to NotRecorded
    [Fact]
    public void ApplyOverride_CompletedSessionToNotRecorded_ThrowsDomainValidationException() {
        var record = CreateRecord(AttendanceStatus.Present);
        var details = new OverrideDetails(
            AttendanceStatus.NotRecorded,
            OverrideReasonCategory.RegistrationError,
            null,
            Guid.NewGuid(),
            "Dr J. Stones",
            IsSessionCompleted: true
        );

        Assert.Throws<DomainValidationException>(() => record.ApplyOverride(details));
    }

    //FR05 (Failed Path), BR21
    //verifies overriding a record to the exact status it already holds is rejected
    [Fact]
    public void ApplyOverride_UnchangedStatus_ThrowsDomainValidationException() {
        var record = CreateRecord(AttendanceStatus.Present);
        var details = new OverrideDetails(
            AttendanceStatus.Present,
            OverrideReasonCategory.RegistrationError,
            null,
            Guid.NewGuid(),
            "Dr J. Stones",
            IsSessionCompleted: true
        );

        Assert.Throws<DomainValidationException>(() => record.ApplyOverride(details));
    }

    //FR05 (Failed Path), BR21
    //runs 3 cases to verify selecting 'Other' without an explanation is always rejected
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ApplyOverride_OtherReasonWithoutExplanation_ThrowsDomainValidationException(string? explanation) {
        var record = CreateRecord(AttendanceStatus.Absent);
        var details = new OverrideDetails(
            AttendanceStatus.Present,
            OverrideReasonCategory.Other,
            explanation,
            Guid.NewGuid(),
            "Dr J. Stones",
            IsSessionCompleted: true
        );

        Assert.Throws<DomainValidationException>(() => record.ApplyOverride(details));
    }

    //FR05 (Failed Path), BR21
    //verify an override is rejected when the responsible user ID is missing
    [Fact]
    public void ApplyOverride_EmptyStaffUserId_ThrowsDomainValidationException() {
        var record = CreateRecord(AttendanceStatus.Absent);
        var details = new OverrideDetails(
            AttendanceStatus.Present,
            OverrideReasonCategory.RegistrationError,
            null,
            Guid.Empty,
            "Dr J. Stones",
            IsSessionCompleted: true
        );

        Assert.Throws<DomainValidationException>(() => record.ApplyOverride(details));
    }

    //FR05 (Failed Path), BR21
    //verify an override is rejected when the responsible staff name is missing
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ApplyOverride_MissingStaffName_ThrowsDomainValidationException(string? staffName) {
        var record = CreateRecord(AttendanceStatus.Absent);
        var details = new OverrideDetails(
            AttendanceStatus.Present,
            OverrideReasonCategory.RegistrationError,
            null,
            Guid.NewGuid(),
            staffName!,
            IsSessionCompleted: true
        );

        Assert.Throws<DomainValidationException>(() => record.ApplyOverride(details));
    }
}