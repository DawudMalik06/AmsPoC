namespace Ams.Modules.AttendanceManagement.Domain;

internal enum AttendanceStatus {
    Present,
    Absent,
    AuthorisedAbsence,
    LateArrival,
    LeftEarly,
    NotRecorded
}