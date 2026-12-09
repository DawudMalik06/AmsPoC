namespace Ams.Contracts.Academic;

public interface IAcademicStructureQuery {
    Task<List<SessionDto>> GetTutorSessionsAsync(string tutorId);
    Task<SessionDto?> GetSessionAsync(Guid sessionId);
    Task<List<ModuleDto>> GetLeaderModulesAsync(string leaderId);
    Task<ModuleCohortDto?> GetModuleCohortAsync(Guid moduleOccurrenceId);
}