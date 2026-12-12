using Ams.Contracts.Academic;
using Ams.Contracts.Attendance;
using Ams.Contracts.Exceptions;
using Ams.Modules.ReportingAndAnalytics.Application.Dtos;
using Ams.Modules.ReportingAndAnalytics.Application.Ports;
using Ams.Modules.ReportingAndAnalytics.Domain;

namespace Ams.Modules.ReportingAndAnalytics.Application.UseCases;

internal sealed class GenerateModuleReportUseCase : IGenerateModuleReportUseCase {
    private readonly IAcademicStructureQuery _academicQuery;
    private readonly IAttendanceQuery _attendanceQuery;
    private readonly List<IAttendanceIndicatorStrategy> _strategies;

    public GenerateModuleReportUseCase(IAcademicStructureQuery academicQuery, IAttendanceQuery attendanceQuery, IEnumerable<IAttendanceIndicatorStrategy> strategies) {
        _academicQuery = academicQuery;
        _attendanceQuery = attendanceQuery;
        _strategies = strategies.ToList();
    }

    public async Task<ModuleReportDto> ExecuteAsync(ReportQuery query) {
        ArgumentNullException.ThrowIfNull(query);
        ValidateFilters(query);

        var cohort = await _academicQuery.GetModuleCohortAsync(query.ModuleOccurrenceId) ?? throw new KeyNotFoundException("Module occurrence not found.");
        if (!EqualsIgnoreCase(cohort.ModuleLeaderUniversityId, query.LeaderUniversityId)) {
            throw new ForbiddenAccessException("Outside led module scope.");
        }

        var attendanceRecords = await _attendanceQuery.GetByModuleAsync(query.ModuleOccurrenceId);
        var (earliestSessionDate, latestSessionDate) = GetCompletedSessionDateBounds(cohort.Sessions);    //provides frontend ui constraints
        var filteredSessionsById = FilterCompletedSessionsByDate(cohort.Sessions, query.FromDate, query.ToDate);
        var recordsByStudent = GroupRecordsByStudent(attendanceRecords, filteredSessionsById);

        var searchTerm = string.IsNullOrWhiteSpace(query.StudentSearch) ? null : query.StudentSearch.Trim();
        var rows = new List<StudentReportRowDto>();
        foreach (var student in cohort.Students) {
            if (!MatchesStudentFilter(student, query.TeachingGroupId, searchTerm)) {
                continue;
            }

            if (!recordsByStudent.TryGetValue(student.StudentId, out var studentRecords)) {
                continue;
            }

            var row = BuildStudentRow(student, studentRecords, filteredSessionsById);
            if (!MatchesStatusFilter(query.ComplianceStatus, row.ComplianceStatus) || !MatchesStatusFilter(query.EscalationStatus, row.EscalationStatus)) {
                continue;
            }

            rows.Add(row);
        }

        rows.Sort((a, b) => string.Compare(a.FullName, b.FullName, StringComparison.OrdinalIgnoreCase));

        return new ModuleReportDto(
            cohort.ModuleOccurrenceId,
            cohort.ModuleCode,
            cohort.ModuleTitle,
            cohort.AcademicYear,
            cohort.Semester,
            cohort.TeachingGroups,
            earliestSessionDate,
            latestSessionDate,
            BuildSummary(rows),
            rows
        );
    }

    private StudentReportRowDto BuildStudentRow(CohortStudentDto student, List<AttendanceRecordDto> studentRecords, Dictionary<Guid, SessionDto> sessionsById) {
        int present = 0, absent = 0, authorisedAbsence = 0, lateArrival = 0, leftEarly = 0; //tally for indicators

        foreach (var r in studentRecords) {     //not recorded outside PoC (only completed sessions)
            switch (r.Status) {
                case AttendanceStatusValues.Present:
                    present++;
                    break;
                case AttendanceStatusValues.Absent:
                    absent++;
                    break;
                case AttendanceStatusValues.AuthorisedAbsence:
                    authorisedAbsence++;
                    break;
                case AttendanceStatusValues.LateArrival:
                    lateArrival++;
                    break;
                case AttendanceStatusValues.LeftEarly:
                    leftEarly++;
                    break;
            }
        }

        //BR18-BR20
        var attended = present + lateArrival + leftEarly;
        var denominator = attended + absent;
        var attendancePercentage = denominator == 0 ? 100m : RoundOneDecimal((decimal)attended * 100 / denominator);
        var consecutiveAbsentWeeks = CalculateConsecutiveAbsentWeeks(studentRecords, sessionsById);

        var metrics = new StudentMetrics(student.StudentId, attendancePercentage, consecutiveAbsentWeeks);
        var (complianceStatus, compliant, escalationStatus, escalated) = EvaluateStrategies(metrics);

        return new StudentReportRowDto(
            student.StudentId,
            student.UniversityId,
            student.FullName,
            attendancePercentage,
            present,
            absent,
            authorisedAbsence,
            lateArrival,
            leftEarly,
            consecutiveAbsentWeeks,
            complianceStatus,
            compliant,
            escalationStatus,
            escalated
        );
    }

    private (string ComplianceStatus, bool Compliant, string EscalationStatus, bool Escalated) EvaluateStrategies(StudentMetrics metrics) {
        //assuming compliant student as base
        var complianceStatus = IndicatorFlag.CompliantStatus;
        var compliant = true;
        var escalationStatus = IndicatorFlag.NoEscalationStatus;
        var escalated = false;

        foreach (var strategy in _strategies) {
            var flag = strategy.Evaluate(metrics);

            if (flag.IndicatorType == IndicatorFlag.ComplianceType) {
                complianceStatus = flag.Status;
                compliant = !flag.IsFlagged;
            }
            else if (flag.IndicatorType == IndicatorFlag.EscalationType) {
                escalationStatus = flag.Status;
                escalated = flag.IsFlagged;
            }
        }

        return (complianceStatus, compliant, escalationStatus, escalated);
    }

    private static (DateOnly? Earliest, DateOnly? Latest) GetCompletedSessionDateBounds(List<SessionDto> sessions) {
        DateOnly? earliest = null;
        DateOnly? latest = null;

        foreach (var session in sessions) {     //future stop
            if (!session.IsCompleted) {
                continue;
            }

            var sessionDate = DateOnly.FromDateTime(session.StartTime.UtcDateTime);
            if (!earliest.HasValue || sessionDate < earliest) {
                earliest = sessionDate;
            }

            if (!latest.HasValue || sessionDate > latest) {
                latest = sessionDate;
            }
        }

        return (earliest, latest);
    }

    private static Dictionary<Guid, SessionDto> FilterCompletedSessionsByDate(List<SessionDto> sessions, DateOnly? fromDate, DateOnly? toDate) {
        var filtered = new Dictionary<Guid, SessionDto>();

        foreach (var session in sessions) {
            if (!session.IsCompleted) {
                continue;
            }

            var sessionDate = DateOnly.FromDateTime(session.StartTime.UtcDateTime);
            if (fromDate.HasValue && sessionDate < fromDate) {
                continue;
            }

            if (toDate.HasValue && sessionDate > toDate) {
                continue;
            }

            filtered[session.SessionId] = session;
        }

        return filtered;
    }

    private static Dictionary<Guid, List<AttendanceRecordDto>> GroupRecordsByStudent(List<AttendanceRecordDto> records, Dictionary<Guid, SessionDto> sessionsById) {
        var grouped = new Dictionary<Guid, List<AttendanceRecordDto>>();

        foreach (var record in records) {
            if (!sessionsById.ContainsKey(record.SessionId)) {
                continue;
            }

            //fresh list on new student
            if (!grouped.TryGetValue(record.StudentId, out var studentRecords)) {
                studentRecords = [];
                grouped[record.StudentId] = studentRecords;
            }

            studentRecords.Add(record);
        }

        return grouped;
    }

    private static bool MatchesStudentFilter(CohortStudentDto student, Guid? teachingGroupId, string? searchTerm) {
        if (teachingGroupId.HasValue && student.TeachingGroupId != teachingGroupId) {
            return false;
        }

        if (searchTerm is null) {
            return true;
        }

        return ContainsIgnoreCase(student.FullName, searchTerm) || ContainsIgnoreCase(student.UniversityId, searchTerm);
    }

    private static int CalculateConsecutiveAbsentWeeks(List<AttendanceRecordDto> studentRecords, Dictionary<Guid, SessionDto> sessionsById) {
        var weekFlags = new SortedDictionary<short, (bool HasEngagement, bool HasAbsence)>();

        foreach (var record in studentRecords) {
            var week = sessionsById[record.SessionId].TeachingWeek;     //accessed by sessiondto (Ams.Contracts/AcademicDtos)
            weekFlags.TryGetValue(week, out var state);     //initially (false, false)

            if (record.Status is AttendanceStatusValues.Present or AttendanceStatusValues.LateArrival or AttendanceStatusValues.LeftEarly) {
                state.HasEngagement = true;
            }
            else if (record.Status == AttendanceStatusValues.Absent) {
                state.HasAbsence = true;
            }

            weekFlags[week] = state;
        }

        var currentStreak = 0;
        var maxStreak = 0;
        short? previousDisengagedWeek = null;

        //authorised absence is skipped ((false, false) case)
        //weeks with no scheduled sessions break the streak
        foreach (var (week, state) in weekFlags) {
            if (!state.HasEngagement && state.HasAbsence) {
                currentStreak = (week == previousDisengagedWeek + 1) ? currentStreak + 1 : 1;

                previousDisengagedWeek = week;
                if (currentStreak > maxStreak) {
                    maxStreak = currentStreak;
                }
            }
            else if (state.HasEngagement) {
                currentStreak = 0;
                previousDisengagedWeek = null;
            }
        }

        return maxStreak;
    }

    private static ModuleReportSummaryDto BuildSummary(List<StudentReportRowDto> rows) {
        var total = rows.Count;
        if (total == 0) {
            return new ModuleReportSummaryDto(0, 0m, 0, 0m, 0, 0m, 0, 0m);
        }

        decimal totalAttendance = 0m;
        int compliant = 0, nonCompliant = 0, escalated = 0;

        foreach (var row in rows) {
            totalAttendance += row.AttendancePercentage;
            if (row.Compliant) {
                compliant++;
            }
            else {
                nonCompliant++;
            }

            if (row.Escalated) {
                escalated++;
            }
        }

        return new ModuleReportSummaryDto(
            total,
            RoundOneDecimal(totalAttendance / total),
            compliant,
            RoundOneDecimal((decimal)compliant * 100 / total),
            nonCompliant,
            RoundOneDecimal((decimal)nonCompliant * 100 / total),
            escalated,
            RoundOneDecimal((decimal)escalated * 100 / total)
        );
    }

    private static void ValidateFilters(ReportQuery query) {
        if (query.FromDate > query.ToDate) {
            throw new DomainValidationException("From date cannot be after To date.");
        }

        if (!string.IsNullOrWhiteSpace(query.ComplianceStatus)) {
            var compliance = query.ComplianceStatus.Trim();
            if (!EqualsIgnoreCase(compliance, IndicatorFlag.CompliantStatus) && !EqualsIgnoreCase(compliance, IndicatorFlag.NonCompliantStatus)) {
                throw new DomainValidationException("Invalid compliance status filter.");
            }
        }

        if (!string.IsNullOrWhiteSpace(query.EscalationStatus)) {
            var escalation = query.EscalationStatus.Trim();
            if (!EqualsIgnoreCase(escalation, IndicatorFlag.EscalatedStatus) && !EqualsIgnoreCase(escalation, IndicatorFlag.NoEscalationStatus)) {
                throw new DomainValidationException("Invalid escalation status filter.");
            }
        }
    }

    private static bool MatchesStatusFilter(string? filter, string actual) => string.IsNullOrWhiteSpace(filter) || EqualsIgnoreCase(filter.Trim(), actual);

    private static bool EqualsIgnoreCase(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

    private static bool ContainsIgnoreCase(string source, string value) => source.Contains(value, StringComparison.OrdinalIgnoreCase);

    private static decimal RoundOneDecimal(decimal value) => Math.Round(value, 1, MidpointRounding.AwayFromZero);
}