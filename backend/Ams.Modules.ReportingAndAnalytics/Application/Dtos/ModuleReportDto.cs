using Ams.Contracts.Academic;

namespace Ams.Modules.ReportingAndAnalytics.Application.Dtos;

public sealed record ModuleReportSummaryDto(
    int TotalStudents,
    decimal MeanAttendancePercentage,
    int CompliantCount,
    decimal CompliantPercentage,
    int NonCompliantCount,
    decimal NonCompliantPercentage,
    int EscalatedCount,
    decimal EscalatedPercentage
);

public sealed record StudentReportRowDto(
    Guid StudentId,
    string UniversityId,
    string FullName,
    decimal AttendancePercentage,
    int PresentCount,
    int AbsentCount,
    int AuthorisedAbsenceCount,
    int LateArrivalCount,
    int LeftEarlyCount,
    int ConsecutiveAbsentWeeks,
    string ComplianceStatus,
    bool Compliant,
    string EscalationStatus,
    bool Escalated
);

public sealed record ModuleReportDto(
    Guid ModuleOccurrenceId,
    string ModuleCode,
    string ModuleTitle,
    string AcademicYear,
    string Semester,
    List<CohortGroupDto> TeachingGroups,
    DateOnly? EarliestSessionDate,
    DateOnly? LatestSessionDate,
    ModuleReportSummaryDto Summary,
    List<StudentReportRowDto> Students
);