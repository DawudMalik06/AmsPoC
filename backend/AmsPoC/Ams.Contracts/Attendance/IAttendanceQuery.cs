namespace Ams.Contracts.Attendance;

public interface IAttendanceQuery {
    Task<SessionRegisterDto> GetRegisterAsync(Guid sessionId, string tutorId);
    Task<List<AuditLogDto>> GetHistoryAsync(Guid recordId, string tutorId);
    Task<List<AttendanceRecordDto>> GetByModuleAsync(Guid moduleOccurrenceId);
}