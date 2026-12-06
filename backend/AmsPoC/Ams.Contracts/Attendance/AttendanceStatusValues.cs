namespace Ams.Contracts.Attendance;
/*
 * shared string constants for attendance statuses
 * keeps the AttendanceStatus enum internal to Attendance Management
 * gives modules compile time safety without coupling to internal domain types
*/
public static class AttendanceStatusValues {
    public const string Present = "Present";
    public const string Absent = "Absent";
    public const string AuthorisedAbsence = "AuthorisedAbsence";
    public const string LateArrival = "LateArrival";
    public const string LeftEarly = "LeftEarly";
    public const string NotRecorded = "NotRecorded";
}