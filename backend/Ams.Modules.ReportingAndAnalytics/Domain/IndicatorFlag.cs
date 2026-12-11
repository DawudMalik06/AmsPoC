namespace Ams.Modules.ReportingAndAnalytics.Domain;

internal sealed record IndicatorFlag(
    string IndicatorType,
    string Status,
    bool IsFlagged,
    string Reason
) {
    //type
    public const string ComplianceType = "Compliance";
    public const string EscalationType = "Escalation";

    //status
    public const string CompliantStatus = "Compliant";
    public const string NonCompliantStatus = "NonCompliant";
    public const string EscalatedStatus = "Escalated";
    public const string NoEscalationStatus = "None";
}