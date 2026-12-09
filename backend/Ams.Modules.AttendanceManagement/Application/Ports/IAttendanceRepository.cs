using Ams.Modules.AttendanceManagement.Domain;

namespace Ams.Modules.AttendanceManagement.Application.Ports;

internal interface IAttendanceRepository {
    Task<AttendanceRecord?> GetByIdAsync(Guid recordId);
    Task<List<AttendanceRecord>> GetBySessionAsync(Guid sessionId);
    Task<List<AttendanceRecord>> GetByModuleAsync(Guid moduleOccurrenceId);
    Task<List<AttendanceAuditLog>> GetAuditLogsAsync(Guid recordId);
    Task SaveOverrideAsync(AttendanceRecord record, AttendanceAuditLog auditLog);
}