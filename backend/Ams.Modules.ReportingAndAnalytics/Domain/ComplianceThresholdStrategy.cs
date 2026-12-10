namespace Ams.Modules.ReportingAndAnalytics.Domain;

internal sealed class ComplianceThresholdStrategy : IAttendanceIndicatorStrategy {
    public IndicatorFlag Evaluate(StudentMetrics metrics) {
        ArgumentNullException.ThrowIfNull(metrics);

        const decimal ComplianceThreshold = 75; //BR14
        if (metrics.AttendancePercentage >= ComplianceThreshold) {
            return new IndicatorFlag(IndicatorFlag.ComplianceType, IndicatorFlag.CompliantStatus, false, "Attendance meets or exceeds the 75% threshold.");
        }

        return new IndicatorFlag(IndicatorFlag.ComplianceType, IndicatorFlag.NonCompliantStatus, true, "Attendance is below the 75% compliance threshold.");
    }
}