using Ams.Modules.ReportingAndAnalytics.Domain;

namespace Ams.Tests;

public sealed class IndicatorStrategyTests {
    //FR11 (Analysis), BR14, BR22
    //verifies attendance >= 75% is marked Compliant and < 75% is flagged as Non-Compliant
    [Theory]
    [InlineData(100.0, false, IndicatorFlag.CompliantStatus)]
    [InlineData(75.0, false, IndicatorFlag.CompliantStatus)]
    [InlineData(74.9, true, IndicatorFlag.NonCompliantStatus)]
    [InlineData(0.0, true, IndicatorFlag.NonCompliantStatus)]
    public void ComplianceThresholdStrategy_Evaluates75PercentBoundary(decimal percentage, bool expectedFlag, string expectedStatus) {
        var strategy = new ComplianceThresholdStrategy();
        var metrics = new StudentMetrics(Guid.NewGuid(), percentage, 0);
        var flag = strategy.Evaluate(metrics);

        Assert.Equal(IndicatorFlag.ComplianceType, flag.IndicatorType);
        Assert.Equal(expectedFlag, flag.IsFlagged);
        Assert.Equal(expectedStatus, flag.Status);
    }

    //FR11 (Analysis), BR15, BR22
    //verifies 2 or more consecutive weeks of absence is flagged as Escalated and under 2 weeks is None
    [Theory]
    [InlineData(0, false, IndicatorFlag.NoEscalationStatus)]
    [InlineData(1, false, IndicatorFlag.NoEscalationStatus)]
    [InlineData(2, true, IndicatorFlag.EscalatedStatus)]
    [InlineData(4, true, IndicatorFlag.EscalatedStatus)]
    public void ConsecutiveAbsenceStrategy_EvaluatesTwoWeekBoundary(int consecutiveWeeks, bool expectedFlag, string expectedStatus) {
        var strategy = new ConsecutiveAbsenceStrategy();
        var metrics = new StudentMetrics(Guid.NewGuid(), 100m, consecutiveWeeks);
        var flag = strategy.Evaluate(metrics);

        Assert.Equal(IndicatorFlag.EscalationType, flag.IndicatorType);
        Assert.Equal(expectedFlag, flag.IsFlagged);
        Assert.Equal(expectedStatus, flag.Status);
    }
}