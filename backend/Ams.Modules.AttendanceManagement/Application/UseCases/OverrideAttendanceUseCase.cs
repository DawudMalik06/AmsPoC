using Ams.Contracts.Academic;
using Ams.Contracts.Attendance;
using Ams.Contracts.Exceptions;
using Ams.Modules.AttendanceManagement.Application.Dtos;
using Ams.Modules.AttendanceManagement.Application.Ports;
using Ams.Modules.AttendanceManagement.Domain;

namespace Ams.Modules.AttendanceManagement.Application.UseCases;

internal sealed class OverrideAttendanceUseCase : IOverrideAttendanceUseCase {
    private readonly IAttendanceRepository _repo;
    private readonly IAcademicStructureQuery _academicQuery;

    public OverrideAttendanceUseCase(IAttendanceRepository repo, IAcademicStructureQuery academicQuery) {
        _repo = repo;
        _academicQuery = academicQuery;
    }

    public async Task<AttendanceRecordDto> ExecuteAsync(OverrideCommand command) {
        ArgumentNullException.ThrowIfNull(command);

        var record = await _repo.GetByIdAsync(command.RecordId) ?? throw new KeyNotFoundException("Attendance record not found.");
        var session = await _academicQuery.GetSessionAsync(record.SessionId);

        if (session is null || !string.Equals(session.TutorUniversityId, command.TutorUniversityId, StringComparison.OrdinalIgnoreCase)) {
            throw new ForbiddenAccessException("Outside assigned class scope.");
        }

        var newStatus = ParseEnum<AttendanceStatus>(command.NewStatus, "Invalid attendance status.");
        var reasonCategory = ParseEnum<OverrideReasonCategory>(command.ReasonCategory, "Invalid override reason category.");

        var details = new OverrideDetails(
            newStatus,
            reasonCategory,
            command.ReasonExplanation,
            command.ChangedByUserId,
            command.ChangedByName,
            session.IsCompleted
        );

        var auditLog = record.ApplyOverride(details);
        await _repo.SaveOverrideAsync(record, auditLog);

        return new AttendanceRecordDto(
            record.AttendanceRecordId,
            record.SessionId,
            record.StudentId,
            record.ModuleOccurrenceId,
            record.Status.ToString(),
            record.UpdatedAt
        );
    }
    //https://learn.microsoft.com/en-us/dotnet/api/system.enum.parse?view=net-10.0
    //string to enum for internal domain entities
    private static TEnum ParseEnum<TEnum>(string? rawValue, string errorMessage) where TEnum : struct {
        if (string.IsNullOrWhiteSpace(rawValue)) {
            throw new DomainValidationException(errorMessage);
        }

        var trimmed = rawValue.Trim();
        if (int.TryParse(trimmed, out _) || !Enum.TryParse<TEnum>(trimmed, ignoreCase: true, out var parsed)) {
            throw new DomainValidationException(errorMessage);
        }

        return parsed;
    }
}