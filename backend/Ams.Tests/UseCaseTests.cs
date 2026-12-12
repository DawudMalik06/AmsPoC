using Ams.Contracts.Academic;
using Ams.Contracts.Attendance;
using Ams.Contracts.Exceptions;
using Ams.Modules.AttendanceManagement.Application.Dtos;
using Ams.Modules.AttendanceManagement.Application.Ports;
using Ams.Modules.AttendanceManagement.Application.UseCases;
using Ams.Modules.AttendanceManagement.Domain;
using Ams.Modules.ReportingAndAnalytics.Application.Dtos;
using Ams.Modules.ReportingAndAnalytics.Application.UseCases;
using Ams.Modules.ReportingAndAnalytics.Domain;

namespace Ams.Tests;

public sealed class UseCaseTests {
    private static readonly Guid ModuleId = Guid.Parse("22222222-2222-2222-2222-222222222201");
    private static readonly Guid GroupAId = Guid.Parse("33333333-3333-3333-3333-333333333301");
    private static readonly Guid GroupBId = Guid.Parse("33333333-3333-3333-3333-333333333302");

    //FR05 (Happy Path), BR08, BR16, BR21
    //verifies an assigned tutors valid override updates the record and adds the audit log
    [Fact]
    public async Task OverrideAttendance_AssignedTutor_PersistsRecordAndAuditLog() {
        var sessionId = Guid.NewGuid();
        var recordId = Guid.NewGuid();
        var record = new AttendanceRecord(recordId, sessionId, Guid.NewGuid(), ModuleId, AttendanceStatus.Absent, DateTimeOffset.UtcNow);

        var repo = new FakeAttendanceRepository(record);
        var session = MakeSession(sessionId, tutorId: "T001", week: 10, start: new DateTimeOffset(2026, 11, 28, 13, 0, 0, TimeSpan.Zero));
        var academic = new FakeAcademicStructureQuery(session: session);

        var useCase = new OverrideAttendanceUseCase(repo, academic);
        var command = new OverrideCommand(recordId, "Present", "Other", "Card reader failed", "T001", Guid.NewGuid(), "Dr J. Stones");
        var result = await useCase.ExecuteAsync(command);

        Assert.Equal(AttendanceStatusValues.Present, result.Status);
        Assert.NotNull(repo.SavedLog);
        Assert.Equal(AttendanceStatus.Absent, repo.SavedLog.PreviousStatus);
        Assert.Equal(AttendanceStatus.Present, repo.SavedLog.NewStatus);
    }

    //FR05 (Failed Path)
    //verifies overriding a non existent attendance record throws KeyNotFoundException (404) and saves no audit log
    [Fact]
    public async Task OverrideAttendance_MissingRecord_ThrowsKeyNotFoundException() {
        var repo = new FakeAttendanceRepository(record: null);
        var academic = new FakeAcademicStructureQuery();

        var useCase = new OverrideAttendanceUseCase(repo, academic);
        var command = new OverrideCommand(Guid.NewGuid(), "Present", "RegistrationError", null, "T001", Guid.NewGuid(), "Dr J. Stones");

        await Assert.ThrowsAsync<KeyNotFoundException>(() => useCase.ExecuteAsync(command));
        Assert.Null(repo.SavedLog);
    }

    //FR05 (Failed Path), BR08
    //verifies a tutor outside the session's assigned scope is rejected with ForbiddenAccessException (403)
    [Fact]
    public async Task OverrideAttendance_UnassignedTutor_ThrowsForbiddenAccessException() {
        var sessionId = Guid.NewGuid();
        var recordId = Guid.NewGuid();
        var record = new AttendanceRecord(recordId, sessionId, Guid.NewGuid(), ModuleId, AttendanceStatus.Absent, DateTimeOffset.UtcNow);

        var repo = new FakeAttendanceRepository(record);
        var session = MakeSession(sessionId, tutorId: "T002", week: 10, start: new DateTimeOffset(2026, 11, 28, 13, 0, 0, TimeSpan.Zero));
        var academic = new FakeAcademicStructureQuery(session: session);

        var useCase = new OverrideAttendanceUseCase(repo, academic);
        var command = new OverrideCommand(recordId, "Present", "RegistrationError", null, "T001", Guid.NewGuid(), "Dr J. Stones");

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => useCase.ExecuteAsync(command));
        Assert.Null(repo.SavedLog);
    }

    //FR11 (Happy Path), BR09, BR14, BR15, BR18-BR20, BR22, BR25
    //verifies attendance %, 75% compliance, 2-week escalation, date bounds and module summary totals
    [Fact]
    public async Task GenerateModuleReport_CalculatesMetricsAndAppliesStrategiesCorrectly() {
        var aliceId = Guid.NewGuid();
        var samId = Guid.NewGuid();

        var s1 = MakeSession(Guid.NewGuid(), "T001", week: 1, start: new DateTimeOffset(2026, 10, 5, 10, 0, 0, TimeSpan.Zero));
        var s2 = MakeSession(Guid.NewGuid(), "T001", week: 2, start: new DateTimeOffset(2026, 10, 12, 10, 0, 0, TimeSpan.Zero));
        var s3 = MakeSession(Guid.NewGuid(), "T001", week: 3, start: new DateTimeOffset(2026, 10, 19, 10, 0, 0, TimeSpan.Zero));
        var s4 = MakeSession(Guid.NewGuid(), "T001", week: 4, start: new DateTimeOffset(2026, 10, 26, 10, 0, 0, TimeSpan.Zero));

        var students = new List<CohortStudentDto> {
            MakeStudent(aliceId, "C00368", "Alice Jones", GroupAId),
            MakeStudent(samId, "C00369", "Sam Owen", GroupAId)
        };
        var cohort = MakeCohort("ML001", students, [s1, s2, s3, s4]);

        //alice: 66.7% (AA excluded per BR18), 1 consec week
        //sam: 50.0%, 2 consec weeks -> Escalated (BR15)
        var records = new List<AttendanceRecordDto> {
            MakeRecord(s1.SessionId, aliceId, AttendanceStatusValues.Present),
            MakeRecord(s2.SessionId, aliceId, AttendanceStatusValues.LateArrival),
            MakeRecord(s3.SessionId, aliceId, AttendanceStatusValues.AuthorisedAbsence),
            MakeRecord(s4.SessionId, aliceId, AttendanceStatusValues.Absent),

            MakeRecord(s1.SessionId, samId, AttendanceStatusValues.Present),
            MakeRecord(s2.SessionId, samId, AttendanceStatusValues.Absent),
            MakeRecord(s3.SessionId, samId, AttendanceStatusValues.Absent),
            MakeRecord(s4.SessionId, samId, AttendanceStatusValues.LeftEarly)
        };

        var report = await CreateReportUseCase(cohort, records).ExecuteAsync(new ReportQuery(ModuleId, "ML001"));

        Assert.Equal(new DateOnly(2026, 10, 5), report.EarliestSessionDate);
        Assert.Equal(new DateOnly(2026, 10, 26), report.LatestSessionDate);
        Assert.Equal(2, report.Summary.TotalStudents);
        Assert.Equal(58.4m, report.Summary.MeanAttendancePercentage);
        Assert.Equal(0, report.Summary.CompliantCount);
        Assert.Equal(2, report.Summary.NonCompliantCount);
        Assert.Equal(1, report.Summary.EscalatedCount);

        var alice = Assert.Single(report.Students, s => s.StudentId == aliceId);
        Assert.Equal(66.7m, alice.AttendancePercentage);
        Assert.Equal(1, alice.AuthorisedAbsenceCount);
        Assert.False(alice.Compliant);
        Assert.False(alice.Escalated);

        var sam = Assert.Single(report.Students, s => s.StudentId == samId);
        Assert.Equal(50.0m, sam.AttendancePercentage);
        Assert.Equal(2, sam.ConsecutiveAbsentWeeks);
        Assert.True(sam.Escalated);
    }

    //FR11 (Failed Path)
    //verifies requesting a report for a non existent module occurrence throws KeyNotFoundException (404)
    [Fact]
    public async Task GenerateModuleReport_MissingModule_ThrowsKeyNotFoundException() {
        var useCase = new GenerateModuleReportUseCase(
            new FakeAcademicStructureQuery(cohort: null),
            new FakeAttendanceQuery([]),
            [new ComplianceThresholdStrategy(), new ConsecutiveAbsenceStrategy()]
        );

        await Assert.ThrowsAsync<KeyNotFoundException>(() => useCase.ExecuteAsync(new ReportQuery(ModuleId, "ML001")));
    }

    //FR11 (Failed Path), BR09
    //verifies a module leader requesting a module they do not lead is rejected with ForbiddenAccessException (403)
    [Fact]
    public async Task GenerateModuleReport_NonModuleLeader_ThrowsForbiddenAccessException() {
        var cohort = MakeCohort("ML002", [], []);
        var useCase = CreateReportUseCase(cohort, []);

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => useCase.ExecuteAsync(new ReportQuery(ModuleId, "ML001")));
    }

    //FR11 (Failed Path), BR27, NFR04
    //verifies an incorrect date range (FromDate > ToDate) is rejected with DomainValidationException (400)
    [Fact]
    public async Task GenerateModuleReport_FromDateAfterToDate_ThrowsDomainValidationException() {
        var cohort = MakeCohort("ML001", [], []);
        var query = new ReportQuery(ModuleId, "ML001", FromDate: new DateOnly(2026, 11, 20), ToDate: new DateOnly(2026, 11, 10));

        await Assert.ThrowsAsync<DomainValidationException>(() => CreateReportUseCase(cohort, []).ExecuteAsync(query));
    }

    //FR11 (Edge Case), BR15, BR18
    //verifies an AuthorisedAbsence week resets the consecutive absence streak
    [Fact]
    public async Task GenerateModuleReport_AuthorisedWeekBreaksConsecutiveAbsenceStreak() {
        var studentId = Guid.NewGuid();
        var s1 = MakeSession(Guid.NewGuid(), "T001", week: 1, start: new DateTimeOffset(2026, 10, 5, 10, 0, 0, TimeSpan.Zero));
        var s2 = MakeSession(Guid.NewGuid(), "T001", week: 2, start: new DateTimeOffset(2026, 10, 12, 10, 0, 0, TimeSpan.Zero));
        var s3 = MakeSession(Guid.NewGuid(), "T001", week: 3, start: new DateTimeOffset(2026, 10, 19, 10, 0, 0, TimeSpan.Zero));

        var cohort = MakeCohort("ML001", [MakeStudent(studentId, "C00368", "Alice Jones", GroupAId)], [s1, s2, s3]);
        var records = new List<AttendanceRecordDto> {
            MakeRecord(s1.SessionId, studentId, AttendanceStatusValues.Absent),
            MakeRecord(s2.SessionId, studentId, AttendanceStatusValues.AuthorisedAbsence),
            MakeRecord(s3.SessionId, studentId, AttendanceStatusValues.Absent)
        };

        var report = await CreateReportUseCase(cohort, records).ExecuteAsync(new ReportQuery(ModuleId, "ML001"));

        var row = Assert.Single(report.Students);   //one single student
        Assert.Equal(1, row.ConsecutiveAbsentWeeks);
        Assert.False(row.Escalated);
    }

    //FR11 (Empty State), BR27, BR28
    //verifies filtering by a teaching group with no matching students returns an empty list/0 in summary totals
    [Fact]
    public async Task GenerateModuleReport_EmptyGroupFilter_ReturnsEmptyStudentsAndZeroSummary() {
        var studentId = Guid.NewGuid();
        var s1 = MakeSession(Guid.NewGuid(), "T001", week: 1, start: new DateTimeOffset(2026, 10, 5, 10, 0, 0, TimeSpan.Zero));

        var cohort = MakeCohort("ML001", [MakeStudent(studentId, "C00367", "John Smith", GroupAId)], [s1]);
        var records = new List<AttendanceRecordDto> { MakeRecord(s1.SessionId, studentId, AttendanceStatusValues.Present) };

        var report = await CreateReportUseCase(cohort, records).ExecuteAsync(new ReportQuery(ModuleId, "ML001", TeachingGroupId: GroupBId));

        Assert.Empty(report.Students);
        Assert.Equal(0, report.Summary.TotalStudents);
        Assert.Equal(0m, report.Summary.MeanAttendancePercentage);
    }

    //helper methods
    private static GenerateModuleReportUseCase CreateReportUseCase(ModuleCohortDto cohort, List<AttendanceRecordDto> records) =>
        new(
            new FakeAcademicStructureQuery(cohort: cohort),
            new FakeAttendanceQuery(records),
            [new ComplianceThresholdStrategy(), new ConsecutiveAbsenceStrategy()]
        );

    private static SessionDto MakeSession(Guid id, string tutorId, short week, DateTimeOffset start) =>
        new(
            SessionId: id,
            ModuleOccurrenceId: ModuleId,
            ModuleCode: "CS301",
            ModuleTitle: "Software Architecture",
            TeachingGroupId: null,
            GroupName: null,
            TutorUniversityId: tutorId,
            SessionTitle: $"Week {week} Session",
            SessionType: "Lecture",
            TeachingWeek: week,
            StartTime: start,
            EndTime: start.AddHours(1),
            IsCompleted: true
        );

    private static CohortStudentDto MakeStudent(Guid id, string universityId, string fullName, Guid? groupId) =>
        new(
            StudentId: id,
            UniversityId: universityId,
            FullName: fullName,
            Email: $"{universityId.ToLowerInvariant()}@student.uni.ac.uk",
            TeachingGroupId: groupId,
            GroupName: groupId == GroupAId ? "Group A" : "Group B"
        );

    private static ModuleCohortDto MakeCohort(string leaderId, List<CohortStudentDto> students, List<SessionDto> sessions) =>
        new(
            ModuleOccurrenceId: ModuleId,
            ModuleCode: "CS301",
            ModuleTitle: "Software Architecture",
            AcademicYear: "2026/27",
            Semester: "Semester 1",
            ModuleLeaderUniversityId: leaderId,
            TeachingGroups: [new CohortGroupDto(GroupAId, "Group A"), new CohortGroupDto(GroupBId, "Group B")],
            Students: students,
            Sessions: sessions
        );

    private static AttendanceRecordDto MakeRecord(Guid sessionId, Guid studentId, string status) =>
        new(
            Guid.NewGuid(),
            sessionId,
            studentId,
            ModuleId,
            status,
            DateTimeOffset.UtcNow
        );

    //directly in memory implementations
    private sealed class FakeAttendanceRepository : IAttendanceRepository {
        private readonly AttendanceRecord? _record;
        public AttendanceAuditLog? SavedLog { get; private set; }

        public FakeAttendanceRepository(AttendanceRecord? record) => _record = record;

        public Task<AttendanceRecord?> GetByIdAsync(Guid recordId) => Task.FromResult(_record);
        public Task SaveOverrideAsync(AttendanceRecord record, AttendanceAuditLog auditLog) {
            SavedLog = auditLog;
            return Task.CompletedTask;
        }

        //not utilised in test (needed by interface)
        public Task<List<AttendanceRecord>> GetBySessionAsync(Guid sessionId) => throw new NotImplementedException();
        public Task<List<AttendanceRecord>> GetByModuleAsync(Guid moduleOccurrenceId) => throw new NotImplementedException();
        public Task<List<AttendanceAuditLog>> GetAuditLogsAsync(Guid recordId) => throw new NotImplementedException();
    }

    private sealed class FakeAcademicStructureQuery : IAcademicStructureQuery {
        private readonly SessionDto? _session;
        private readonly ModuleCohortDto? _cohort;

        public FakeAcademicStructureQuery(SessionDto? session = null, ModuleCohortDto? cohort = null) {
            _session = session;
            _cohort = cohort;
        }

        public Task<SessionDto?> GetSessionAsync(Guid sessionId) => Task.FromResult(_session);
        public Task<ModuleCohortDto?> GetModuleCohortAsync(Guid moduleOccurrenceId) => Task.FromResult(_cohort);

        //not utilised in test (needed by interface)
        public Task<List<SessionDto>> GetTutorSessionsAsync(string tutorId) => throw new NotImplementedException();
        public Task<List<ModuleDto>> GetLeaderModulesAsync(string leaderId) => throw new NotImplementedException();
    }

    private sealed class FakeAttendanceQuery : IAttendanceQuery {
        private readonly List<AttendanceRecordDto> _records;
        public FakeAttendanceQuery(List<AttendanceRecordDto> records) => _records = records;

        public Task<List<AttendanceRecordDto>> GetByModuleAsync(Guid moduleOccurrenceId) => Task.FromResult(_records);

        //not utilised in test (needed by interface)
        public Task<SessionRegisterDto> GetRegisterAsync(Guid sessionId, string tutorUniversityId) => throw new NotImplementedException();
        public Task<List<AuditLogDto>> GetHistoryAsync(Guid recordId, string tutorUniversityId) => throw new NotImplementedException();
    }
}