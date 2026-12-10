namespace Ams.Modules.ReportingAndAnalytics.Application.Dtos;

//report filters (BR27)
//null == filter was not applied
public sealed record ReportQuery(
    Guid ModuleOccurrenceId,
    string LeaderUniversityId,
    string? StudentSearch = null,
    Guid? TeachingGroupId = null,
    DateOnly? FromDate = null,
    DateOnly? ToDate = null,
    string? ComplianceStatus = null,
    string? EscalationStatus = null
);