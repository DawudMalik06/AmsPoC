using Ams.Contracts.Academic;
using Ams.Contracts.Attendance;
using Ams.Contracts.Exceptions;
using Ams.Modules.AttendanceManagement.Application.Ports;

namespace Ams.Modules.AttendanceManagement.Application.Queries;

//enforces tutor scope and maps internal domain models to public DTOs in memory
//IAttendanceQuery located in Ams.Contracts as it is a cross-module contract
internal sealed class AttendanceQueries : IAttendanceQuery {
    private readonly IAttendanceRepository _repo;
    private readonly IAcademicStructureQuery _academicQuery;

    public AttendanceQueries(IAttendanceRepository repo, IAcademicStructureQuery academicQuery) {
        _repo = repo;
        _academicQuery = academicQuery;
    }

    public async Task<SessionRegisterDto> GetRegisterAsync(Guid sessionId, string tutorId) {
        var session = await _academicQuery.GetSessionAsync(sessionId) ?? throw new KeyNotFoundException("Teaching session not found.");

        if (!string.Equals(session.TutorUniversityId, tutorId, StringComparison.OrdinalIgnoreCase)) {
            throw new ForbiddenAccessException("Outside assigned class scope.");
        }

        var cohort = await _academicQuery.GetModuleCohortAsync(session.ModuleOccurrenceId) ?? throw new KeyNotFoundException("Module cohort not found.");
        var records = await _repo.GetBySessionAsync(sessionId);

        var studentsById = new Dictionary<Guid, CohortStudentDto>(cohort.Students.Count);
        foreach (var student in cohort.Students) {
            studentsById[student.StudentId] = student;
        }

        var items = new List<SessionRegisterItemDto>(records.Count);
        foreach (var r in records) {
            if (!studentsById.TryGetValue(r.StudentId, out var student)) {
                continue;
            }

            items.Add(new SessionRegisterItemDto(
                r.AttendanceRecordId,
                r.StudentId,
                student.UniversityId,
                student.FullName,
                r.Status.ToString(),
                r.UpdatedAt
            ));
        }

        items.Sort((a, b) => string.Compare(a.StudentFullName, b.StudentFullName, StringComparison.OrdinalIgnoreCase));

        return new SessionRegisterDto(
            session.SessionId,
            session.ModuleOccurrenceId,
            session.ModuleCode,
            session.SessionTitle,
            session.GroupName,
            session.TeachingWeek,
            session.StartTime,
            session.EndTime,
            items
        );
    }

    public async Task<List<AuditLogDto>> GetHistoryAsync(Guid recordId, string tutorId) {
        var record = await _repo.GetByIdAsync(recordId) ?? throw new KeyNotFoundException("Attendance record not found.");
        var session = await _academicQuery.GetSessionAsync(record.SessionId);

        if (session is null || !string.Equals(session.TutorUniversityId, tutorId, StringComparison.OrdinalIgnoreCase)) {
            throw new ForbiddenAccessException("Outside assigned class scope.");
        }

        var logs = await _repo.GetAuditLogsAsync(recordId);
        var result = new List<AuditLogDto>(logs.Count);

        foreach (var l in logs) {
            result.Add(new AuditLogDto(
                l.AuditLogId,
                l.AttendanceRecordId,
                l.PreviousStatus.ToString(),
                l.NewStatus.ToString(),
                l.ReasonCategory.ToString(),
                l.ReasonExplanation,
                l.ChangedByUserId,
                l.ChangedByName,
                l.ChangedAt
            ));
        }

        return result;
    }

    public async Task<List<AttendanceRecordDto>> GetByModuleAsync(Guid moduleOccurrenceId) {
        var records = await _repo.GetByModuleAsync(moduleOccurrenceId);
        var result = new List<AttendanceRecordDto>(records.Count);

        foreach (var r in records) {
            result.Add(new AttendanceRecordDto(
                r.AttendanceRecordId,
                r.SessionId,
                r.StudentId,
                r.ModuleOccurrenceId,
                r.Status.ToString(),
                r.UpdatedAt
            ));
        }

        return result;
    }
}