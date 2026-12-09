using Ams.Contracts.Academic;
using Microsoft.EntityFrameworkCore;

namespace Ams.Modules.AcademicStructureAndSync.Infrastructure.Persistence;

//IAcademicStructureQuery located in Ams.Contracts as it is a cross-module contract
//queries AcademicDbContext directly
//application/repository layers are intentionally omitted (unneccessary for read only module)
internal sealed class EfAcademicStructureQuery : IAcademicStructureQuery {
    private readonly AcademicDbContext _db;

    public EfAcademicStructureQuery(AcademicDbContext db) {
        _db = db;
    }

    public async Task<List<SessionDto>> GetTutorSessionsAsync(string tutorId) {
        if (string.IsNullOrWhiteSpace(tutorId)) {
            return [];
        }

        var trimmedTutorId = tutorId.Trim();

        return await (
            from ts in _db.TeachingSessions.AsNoTracking()
            join mo in _db.ModuleOccurrences.AsNoTracking() on ts.ModuleOccurrenceId equals mo.ModuleOccurrenceId
            join tg in _db.TeachingGroups.AsNoTracking() on ts.TeachingGroupId equals tg.TeachingGroupId into groupJoin
            from tg in groupJoin.DefaultIfEmpty()
            where ts.TutorUniversityId == trimmedTutorId
            orderby ts.StartTime
            select new SessionDto(
                ts.SessionId,
                ts.ModuleOccurrenceId,
                mo.ModuleCode,
                mo.ModuleTitle,
                ts.TeachingGroupId,
                tg != null ? tg.GroupName : null,
                ts.TutorUniversityId,
                ts.SessionTitle,
                ts.SessionType,
                ts.TeachingWeek,
                ts.StartTime,
                ts.EndTime,
                ts.IsCompleted
            )
        ).ToListAsync();
    }

    public Task<SessionDto?> GetSessionAsync(Guid sessionId) {
        return (
            from ts in _db.TeachingSessions.AsNoTracking()
            join mo in _db.ModuleOccurrences.AsNoTracking() on ts.ModuleOccurrenceId equals mo.ModuleOccurrenceId
            join tg in _db.TeachingGroups.AsNoTracking() on ts.TeachingGroupId equals tg.TeachingGroupId into groupJoin
            from tg in groupJoin.DefaultIfEmpty()
            where ts.SessionId == sessionId
            select new SessionDto(
                ts.SessionId,
                ts.ModuleOccurrenceId,
                mo.ModuleCode,
                mo.ModuleTitle,
                ts.TeachingGroupId,
                tg != null ? tg.GroupName : null,
                ts.TutorUniversityId,
                ts.SessionTitle,
                ts.SessionType,
                ts.TeachingWeek,
                ts.StartTime,
                ts.EndTime,
                ts.IsCompleted
            )
        ).FirstOrDefaultAsync();
    }

    public async Task<List<ModuleDto>> GetLeaderModulesAsync(string leaderId) {
        if (string.IsNullOrWhiteSpace(leaderId)) {
            return [];
        }

        var trimmedLeaderId = leaderId.Trim();

        return await (
            from mo in _db.ModuleOccurrences.AsNoTracking()
            where mo.ModuleLeaderUniversityId == trimmedLeaderId
            orderby mo.AcademicYear descending, mo.ModuleCode
            select new ModuleDto(
                mo.ModuleOccurrenceId,
                mo.ModuleCode,
                mo.ModuleTitle,
                mo.AcademicYear,
                mo.Semester,
                mo.ModuleLeaderUniversityId
            )
        ).ToListAsync();
    }

    public async Task<ModuleCohortDto?> GetModuleCohortAsync(Guid moduleOccurrenceId) {
        var module = await (
            from mo in _db.ModuleOccurrences.AsNoTracking()
            where mo.ModuleOccurrenceId == moduleOccurrenceId
            select mo
        ).FirstOrDefaultAsync();

        if (module is null) {
            return null;
        }

        var groups = await (
            from tg in _db.TeachingGroups.AsNoTracking()
            where tg.ModuleOccurrenceId == moduleOccurrenceId
            orderby tg.GroupName
            select new CohortGroupDto(
                tg.TeachingGroupId, 
                tg.GroupName
            )
        ).ToListAsync();

        var students = await (
            from me in _db.ModuleEnrolments.AsNoTracking()
            join st in _db.Students.AsNoTracking() on me.StudentId equals st.StudentId
            join tg in _db.TeachingGroups.AsNoTracking() on me.TeachingGroupId equals tg.TeachingGroupId into groupJoin
            from tg in groupJoin.DefaultIfEmpty()
            where me.ModuleOccurrenceId == moduleOccurrenceId
            orderby st.FullName
            select new CohortStudentDto(
                st.StudentId,
                st.UniversityId,
                st.FullName,
                st.Email,
                me.TeachingGroupId,
                tg != null ? tg.GroupName : null
            )
        ).ToListAsync();

        var sessions = await (
            from ts in _db.TeachingSessions.AsNoTracking()
            join tg in _db.TeachingGroups.AsNoTracking() on ts.TeachingGroupId equals tg.TeachingGroupId into groupJoin
            from tg in groupJoin.DefaultIfEmpty()
            where ts.ModuleOccurrenceId == moduleOccurrenceId
            orderby ts.StartTime
            select new SessionDto(
                ts.SessionId,
                ts.ModuleOccurrenceId,
                module.ModuleCode,
                module.ModuleTitle,
                ts.TeachingGroupId,
                tg != null ? tg.GroupName : null,
                ts.TutorUniversityId,
                ts.SessionTitle,
                ts.SessionType,
                ts.TeachingWeek,
                ts.StartTime,
                ts.EndTime,
                ts.IsCompleted
            )
        ).ToListAsync();

        return new ModuleCohortDto(
            module.ModuleOccurrenceId,
            module.ModuleCode,
            module.ModuleTitle,
            module.AcademicYear,
            module.Semester,
            module.ModuleLeaderUniversityId,
            groups,
            students,
            sessions
        );
    }
}