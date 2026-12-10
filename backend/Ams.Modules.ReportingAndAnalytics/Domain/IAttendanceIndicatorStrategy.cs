namespace Ams.Modules.ReportingAndAnalytics.Domain;

internal interface IAttendanceIndicatorStrategy {
    IndicatorFlag Evaluate(StudentMetrics metrics);
}