namespace Ams.Modules.ReportingAndAnalytics.Domain;

internal sealed class ConsecutiveAbsenceStrategy : IAttendanceIndicatorStrategy {
    public IndicatorFlag Evaluate(StudentMetrics metrics) {
        ArgumentNullException.ThrowIfNull(metrics);

        const int EscalationThresholdWeeks = 2; //BR15
        if (metrics.ConsecutiveAbsentWeeks >= EscalationThresholdWeeks) {
            return new IndicatorFlag(IndicatorFlag.EscalationType, IndicatorFlag.EscalatedStatus, true, "No recorded engagement for two or more consecutive teaching weeks.");
        }

        return new IndicatorFlag(IndicatorFlag.EscalationType, IndicatorFlag.NoEscalationStatus, false, "No consecutive absence escalation triggered.");
    }
}