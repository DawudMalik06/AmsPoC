export type RoleName = 'Tutor' | 'ModuleLeader';

//runtime lookups
export const STATUS_LABELS = {
    Present: 'Present',
    Absent: 'Absent',
    LateArrival: 'Late Arrival',
    LeftEarly: 'Left Early',
    AuthorisedAbsence: 'Authorised Absence',
    NotRecorded: 'Not Recorded',
} as const;

export const REASON_LABELS = {
    RegistrationError: 'Registration Error',
    TechnicalProblem: 'Technical Problem',
    LateArrival: 'Late Arrival',
    AuthorisedAbsence: 'Authorised Absence',
    IncorrectClassOrStudent: 'Incorrect Class or Student',
    Other: 'Other',
} as const;

//compiletime types
export type AttendanceStatus = keyof typeof STATUS_LABELS;
export type OverridableStatus = Exclude<AttendanceStatus, 'NotRecorded'>; //BR20 - NotRecorded is excluded from the FR05 override
export type OverrideReasonCategory = keyof typeof REASON_LABELS;

//dropdown arrays
export const OVERRIDABLE_STATUS_OPTIONS = (
    Object.entries(STATUS_LABELS) as [AttendanceStatus, string][]
).filter((entry): entry is [OverridableStatus, string] => entry[0] !== 'NotRecorded').map(([value, label]) => ({ value, label }));

export const OVERRIDE_REASON_OPTIONS = (
    Object.entries(REASON_LABELS) as [OverrideReasonCategory, string][]
).map(([value, label]) => ({ value, label }));

export interface AuthSession {
    token: string;
    userId: string;
    universityId: string;
    fullName: string;
    roleName: RoleName;
}

export interface SessionDto {
    sessionId: string;
    moduleOccurrenceId: string;
    moduleCode: string;
    moduleTitle: string;
    teachingGroupId: string | null;
    groupName: string | null;
    tutorUniversityId: string;
    sessionTitle: string;
    sessionType: string;
    teachingWeek: number;
    startTime: string;
    endTime: string;
    isCompleted: boolean;
}

export interface ModuleDto {
    moduleOccurrenceId: string;
    moduleCode: string;
    moduleTitle: string;
    academicYear: string;
    semester: string;
    moduleLeaderUniversityId: string;
}

export interface SessionRegisterItemDto {
    attendanceRecordId: string;
    studentId: string;
    studentUniversityId: string;
    studentFullName: string;
    status: AttendanceStatus;
    updatedAt: string;
}

export interface SessionRegisterDto {
    sessionId: string;
    moduleOccurrenceId: string;
    moduleCode: string;
    sessionTitle: string;
    groupName: string | null;
    teachingWeek: number;
    startTime: string;
    endTime: string;
    records: SessionRegisterItemDto[];
}

export interface AttendanceRecordDto {
    attendanceRecordId: string;
    sessionId: string;
    studentId: string;
    moduleOccurrenceId: string;
    status: AttendanceStatus;
    updatedAt: string;
}

export interface OverridePayload { //overridRequest in backend
    newStatus: OverridableStatus;
    reasonCategory: OverrideReasonCategory;
    reasonExplanation: string | null;
}

export interface AuditLogDto {
    auditLogId: string;
    attendanceRecordId: string;
    previousStatus: AttendanceStatus;
    newStatus: AttendanceStatus;
    reasonCategory: OverrideReasonCategory;
    reasonExplanation: string | null;
    changedByUserId: string;
    changedByName: string;
    changedAt: string;
}

export interface CohortGroupDto {
    teachingGroupId: string;
    groupName: string;
}

export interface ModuleReportSummaryDto {
    totalStudents: number;
    meanAttendancePercentage: number;
    compliantCount: number;
    compliantPercentage: number;
    nonCompliantCount: number;
    nonCompliantPercentage: number;
    escalatedCount: number;
    escalatedPercentage: number;
}

export interface StudentReportRowDto {
    studentId: string;
    universityId: string;
    fullName: string;
    attendancePercentage: number;
    presentCount: number;
    absentCount: number;
    authorisedAbsenceCount: number;
    lateArrivalCount: number;
    leftEarlyCount: number;
    consecutiveAbsentWeeks: number;
    complianceStatus: 'Compliant' | 'NonCompliant';
    compliant: boolean;
    escalationStatus: 'Escalated' | 'None';
    escalated: boolean;
}

export interface ModuleReportDto {
    moduleOccurrenceId: string;
    moduleCode: string;
    moduleTitle: string;
    academicYear: string;
    semester: string;
    teachingGroups: CohortGroupDto[];
    earliestSessionDate: string | null;
    latestSessionDate: string | null;
    summary: ModuleReportSummaryDto;
    students: StudentReportRowDto[];
}

export interface ReportFilterParams { //reportQuery in backend
    studentSearch: string;
    teachingGroupId: string;
    fromDate: string;
    toDate: string;
    complianceStatus: string;
    escalationStatus: string;
}