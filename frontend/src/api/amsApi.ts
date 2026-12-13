import type {
    AttendanceRecordDto,
    AuditLogDto,
    AuthSession,
    ModuleDto,
    ModuleReportDto,
    OverridePayload,
    ReportFilterParams,
    SessionDto,
    SessionRegisterDto,
} from '../types/ams';

const API_BASE_URL = 'http://localhost:8080';

export class ApiError extends Error {
    status: number;

    constructor(status: number, message: string) {
        super(message);
        this.status = status;
    }
}

async function request<T>(path: string, token?: string, options: RequestInit = {}): Promise<T> {
    const headers: Record<string, string> = {
        'Content-Type': 'application/json',
    };

    if (token) {
        headers.Authorization = `Bearer ${token}`;
    }

    let response: Response;
    try {
        response = await fetch(`${API_BASE_URL}${path}`, { ...options, headers }); //unpacks options but not headers
    } catch {
        throw new ApiError(0, 'Unable to reach the server. Check that the backend container is running.');
    }

    const contentType = response.headers.get('content-type') ?? '';
    const data = contentType.includes('application/json') ? await response.json() : null;

    if (!response.ok) {
        const message = (typeof data?.error === 'string' && data.error) || `Request failed (${response.status}).`;
        throw new ApiError(response.status, message);
    }

    return data as T;
}

export function login(email: string, password: string): Promise<AuthSession> {
    return request<AuthSession>('/api/auth/login', undefined, {
        method: 'POST',
        body: JSON.stringify({ email, password }),
    });
}

export function getTutorSessions(token: string): Promise<SessionDto[]> {
    return request<SessionDto[]>('/api/academic/tutor/sessions', token);
}

export function getLeaderModules(token: string): Promise<ModuleDto[]> {
    return request<ModuleDto[]>('/api/academic/leader/modules', token);
}

export function getSessionRegister(sessionId: string, token: string): Promise<SessionRegisterDto> {
    return request<SessionRegisterDto>(`/api/attendance/sessions/${sessionId}/register`, token);
}

export function overrideAttendance(recordId: string, payload: OverridePayload, token: string): Promise<AttendanceRecordDto> {
    return request<AttendanceRecordDto>(`/api/attendance/records/${recordId}/override`, token, {
        method: 'PUT',
        body: JSON.stringify(payload),
    });
}

export function getAuditHistory(recordId: string, token: string): Promise<AuditLogDto[]> {
    return request<AuditLogDto[]>(`/api/attendance/records/${recordId}/history`, token);
}

export function getModuleReport(moduleOccurrenceId: string, filters: ReportFilterParams, token: string): Promise<ModuleReportDto> {
    const params = new URLSearchParams();
    if (filters.studentSearch.trim()) params.set('studentSearch', filters.studentSearch.trim());
    if (filters.teachingGroupId) params.set('teachingGroupId', filters.teachingGroupId);
    if (filters.fromDate) params.set('fromDate', filters.fromDate);
    if (filters.toDate) params.set('toDate', filters.toDate);
    if (filters.complianceStatus) params.set('complianceStatus', filters.complianceStatus);
    if (filters.escalationStatus) params.set('escalationStatus', filters.escalationStatus);

    const queryString = params.toString();
    const suffix = queryString ? `?${queryString}` : '';
    return request<ModuleReportDto>(`/api/reports/modules/${moduleOccurrenceId}${suffix}`, token);
}