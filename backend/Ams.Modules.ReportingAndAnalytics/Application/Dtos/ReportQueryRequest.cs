namespace Ams.Modules.ReportingAndAnalytics.Application.Dtos;

//only includes fields supplied by the SPA
//JWT claims are added separately by the backend
public sealed record ReportQueryRequest(
    string? StudentSearch = null,
    Guid? TeachingGroupId = null,
    DateOnly? FromDate = null,
    DateOnly? ToDate = null,
    string? ComplianceStatus = null,
    string? EscalationStatus = null
);