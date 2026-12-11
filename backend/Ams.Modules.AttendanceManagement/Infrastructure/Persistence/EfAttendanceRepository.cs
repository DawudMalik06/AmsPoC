using Ams.Modules.AttendanceManagement.Application.Ports;
using Ams.Modules.AttendanceManagement.Domain;
using Microsoft.EntityFrameworkCore;

namespace Ams.Modules.AttendanceManagement.Infrastructure.Persistence;

internal sealed class EfAttendanceRepository : IAttendanceRepository {
    private readonly AttendanceDbContext _db;

    public EfAttendanceRepository(AttendanceDbContext db) {
        _db = db;
    }

    //tracked as it can be changed (override)
    public Task<AttendanceRecord?> GetByIdAsync(Guid recordId) {
        return (
            from ar in _db.AttendanceRecords
            where ar.AttendanceRecordId == recordId
            select ar
        ).FirstOrDefaultAsync();
    }

    public Task<List<AttendanceRecord>> GetBySessionAsync(Guid sessionId) {
        return (
            from ar in _db.AttendanceRecords.AsNoTracking()
            where ar.SessionId == sessionId
            select ar
        ).ToListAsync();
    }

    public Task<List<AttendanceRecord>> GetByModuleAsync(Guid moduleOccurrenceId) {
        return (
            from ar in _db.AttendanceRecords.AsNoTracking()
            where ar.ModuleOccurrenceId == moduleOccurrenceId
            select ar
        ).ToListAsync();
    }

    public Task<List<AttendanceAuditLog>> GetAuditLogsAsync(Guid recordId) {
        return (
            from al in _db.AttendanceAuditLogs.AsNoTracking()
            where al.AttendanceRecordId == recordId
            orderby al.ChangedAt descending
            select al
        ).ToListAsync();
    }

    public async Task SaveOverrideAsync(AttendanceRecord record, AttendanceAuditLog auditLog) {
        if (_db.Entry(record).State == EntityState.Detached) {  //fallback for untracked (tracking handles updates automatically)
            _db.AttendanceRecords.Update(record);
        }

        _db.AttendanceAuditLogs.Add(auditLog);
        await _db.SaveChangesAsync();   //update and insert
    }
}