namespace Ams.Modules.ReportingAndAnalytics.Domain;

internal sealed record StudentMetrics(
    Guid StudentId,
    decimal AttendancePercentage,
    int ConsecutiveAbsentWeeks
);