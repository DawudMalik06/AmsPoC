import { useEffect, useState, type SubmitEvent } from 'react';
import {
    ApiError,
    getAuditHistory,
    getSessionRegister,
    getTutorSessions,
    overrideAttendance,
} from '../api/amsApi';
import { InfoTooltip } from '../components/InfoToolTip';
import { AttendanceStatusBadge } from '../components/StatusBadge';
import {
    REASON_LABELS,
    STATUS_LABELS,
    type AuditLogDto,
    type AuthSession,
    type OverridableStatus,
    type OverrideReasonCategory,
    type SessionDto,
    type SessionRegisterDto,
    type SessionRegisterItemDto,
} from '../types/ams';

interface TutorDashboardProps {
    session: AuthSession;
    onUnauthorised: () => void;
}

type PanelMode = 'override' | 'history';

interface FieldErrors {     //for write fails
    status?: string;
    reason?: string;
    explanation?: string;
}

const AUDIT_DATE_FORMATTER = new Intl.DateTimeFormat('en-GB', {
    day: '2-digit',
    month: 'short',
    hour: '2-digit',
    minute: '2-digit',
    hour12: false,
});

export function TutorDashboard({ session, onUnauthorised }: TutorDashboardProps) {
    const [sessions, setSessions] = useState<SessionDto[]>([]);
    const [selectedSessionId, setSelectedSessionId] = useState('');
    const [register, setRegister] = useState<SessionRegisterDto | null>(null);
    const [loadingRegister, setLoadingRegister] = useState(false);
    const [pageError, setPageError] = useState<string | null>(null);

    const [selectedRecordId, setSelectedRecordId] = useState<string | null>(null);
    const [panelMode, setPanelMode] = useState<PanelMode>('override');
    const [auditLogs, setAuditLogs] = useState<AuditLogDto[]>([]);
    const [loadingAudit, setLoadingAudit] = useState(false);

    const [newStatus, setNewStatus] = useState<OverridableStatus | ''>('');
    const [reasonCategory, setReasonCategory] = useState<OverrideReasonCategory | ''>('');
    const [explanation, setExplanation] = useState('');
    const [fieldErrors, setFieldErrors] = useState<FieldErrors>({});
    const [panelError, setPanelError] = useState<string | null>(null);     //specific errors related to the RHS panel
    const [saving, setSaving] = useState(false);

    const [confirmation, setConfirmation] = useState<string | null>(null);

    useEffect(() => {
        let cancelled = false;

        async function loadSessions() {
            try {
                const data = await getTutorSessions(session.token);
                if (cancelled) return;
                setSessions(data);
                if (data.length > 0) {
                    setSelectedSessionId(data[data.length - 1].sessionId);  //latest session
                }
            } catch (err) {
                if (cancelled) return;
                if (err instanceof ApiError && err.status === 401) {
                    onUnauthorised();
                    return;
                }
                setPageError(err instanceof Error ? err.message : 'Failed to load assigned sessions.');
            }
        }

        void loadSessions();
        return () => {
            cancelled = true;
        };
    }, [session.token, onUnauthorised]);

    useEffect(() => {
        if (!selectedSessionId) return;
        let cancelled = false;

        async function loadRegister() {
            setLoadingRegister(true);
            setPageError(null);
            try {
                const data = await getSessionRegister(selectedSessionId, session.token);
                if (cancelled) return;
                setRegister(data);
            } catch (err) {
                if (cancelled) return;
                if (err instanceof ApiError && err.status === 401) {
                    onUnauthorised();
                    return;
                }
                setPageError(err instanceof Error ? err.message : 'Failed to load session register.');
            } finally {
                if (!cancelled) setLoadingRegister(false);
            }
        }

        void loadRegister();
        return () => {
            cancelled = true;
        };
    }, [selectedSessionId, session.token, onUnauthorised]);

    useEffect(() => {   //single record audit logs for inspection
        if (!selectedRecordId) return;
        const recordId = selectedRecordId;  //captures as string type only
        let cancelled = false;

        async function loadAuditHistory() {
            setLoadingAudit(true);
            setPanelError(null);
            try {
                const logs = await getAuditHistory(recordId, session.token);
                if (cancelled) return;
                setAuditLogs(logs);
            } catch (err) {
                if (cancelled) return;
                if (err instanceof ApiError && err.status === 401) {
                    onUnauthorised();
                    return;
                }
                setPanelError(err instanceof Error ? err.message : 'Failed to load change history.');
            } finally {
                if (!cancelled) setLoadingAudit(false);
            }
        }

        void loadAuditHistory();
        return () => {
            cancelled = true;
        };
    }, [selectedRecordId, session.token, onUnauthorised]);

    function openPanel(entry: SessionRegisterItemDto, mode: PanelMode) {
        setSelectedRecordId(entry.attendanceRecordId);  //needed to track records
        setPanelMode(mode);
        setNewStatus('');
        setReasonCategory('');
        setExplanation('');
        setFieldErrors({});
        setPanelError(null);
    }

    function closePanel() {
        setSelectedRecordId(null);
        setAuditLogs([]);
        setPanelError(null);
    }

    function handleSessionChange(nextSessionId: string) {
        setSelectedSessionId(nextSessionId);
        closePanel();
        setConfirmation(null);
    }

    //derived from register so current status auto-updates after a save
    //full obj required here rather than just recordId for property access
    const selectedEntry = register?.records.find((r) => r.attendanceRecordId === selectedRecordId) ?? null;

    async function handleSaveOverride(event: SubmitEvent<HTMLFormElement>) {
        event.preventDefault();
        if (!selectedEntry) return;

        setPanelError(null);
        const errors: FieldErrors = {};

        if (!newStatus) {
            errors.status = 'Select a new attendance status';
        } else if (newStatus === selectedEntry.status) {
            errors.status = 'New status must differ from the current status';
        }

        if (!reasonCategory) {
            errors.reason = 'Select a correction reason';
        }

        if (reasonCategory === 'Other' && !explanation.trim()) {
            errors.explanation = "Explanation is required when 'Other' is selected";
        }

        setFieldErrors(errors);
        if (Object.keys(errors).length > 0 || !newStatus || !reasonCategory) return; //confirm not null before access

        const previousLabel = STATUS_LABELS[selectedEntry.status];
        const nextLabel = STATUS_LABELS[newStatus];
        const studentName = selectedEntry.studentFullName;
        const reasonExplanation =  explanation.trim() || null;

        setSaving(true);
        try {
            await overrideAttendance(selectedEntry.attendanceRecordId, {newStatus, reasonCategory, reasonExplanation}, session.token);
            const [updatedRegister, updatedLogs] = await Promise.all([
                getSessionRegister(selectedSessionId, session.token),       //refetches to update status in ui
                getAuditHistory(selectedEntry.attendanceRecordId, session.token)
            ]);

            setRegister(updatedRegister);
            setAuditLogs(updatedLogs);
            setNewStatus('');
            setReasonCategory('');
            setExplanation('');
            setConfirmation(`Attendance updated for ${studentName} (${previousLabel} → ${nextLabel})`);
        } catch (err) {
            if (err instanceof ApiError && err.status === 401) {
                onUnauthorised();
                return;
            }
            setPanelError(err instanceof Error ? err.message : 'Unable to save attendance override.');
        } finally {
            setSaving(false);
        }
    }

    return (
        <main className="mx-auto w-full max-w-[105rem] px-6 py-7 lg:px-10">
            <div className="grid grid-cols-1 items-start gap-7 lg:grid-cols-12">
                <div className="lg:col-span-7">
                    <h1 className="mb-5 text-3xl font-bold text-slate-900">
                        Tutor Class Register and Attendance Override
                    </h1>

                    <div className="mb-5 flex flex-wrap items-center gap-3">
                        <label htmlFor="session-select" className="text-base font-semibold text-slate-800">
                            Assigned Session:
                        </label>
                        <select
                            id="session-select"
                            value={selectedSessionId}
                            disabled={sessions.length === 0}
                            onChange={(e) => handleSessionChange(e.target.value)}
                            className="min-w-80 rounded-md border border-slate-400 bg-white px-3.5 py-2.5 text-base text-slate-900 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-sky-700"
                        >
                            {sessions.length === 0 ? (
                                <option value="">No assigned sessions</option>
                            ) : (
                                sessions.map((s) => (
                                    <option key={s.sessionId} value={s.sessionId}>
                                        {s.moduleCode} - {s.sessionTitle}{s.groupName ? ` (${s.groupName})` : ''}
                                    </option>
                                ))
                            )}
                        </select>
                    </div>

                    {pageError && (
                        <div role="alert" className="mb-5 flex items-center gap-2.5 rounded-md border border-red-300 bg-red-50 px-4 py-3 text-base font-medium text-red-900">
                            ⚠︎ {pageError}
                        </div>
                    )}

                    {confirmation && (
                        <div role="status" className="mb-5 flex items-center justify-between gap-3 rounded-md border border-dashed border-emerald-500 bg-emerald-50 px-4 py-3 text-base font-semibold text-emerald-900">
                            <span>✓ {confirmation}</span>
                            <button type="button" onClick={() => setConfirmation(null)} className="cursor-pointer rounded px-2.5 py-1 text-sm font-semibold text-emerald-900 hover:bg-emerald-100">
                                Dismiss
                            </button>
                        </div>
                    )}

                    <section className="overflow-hidden rounded-lg border border-slate-200 bg-white shadow-xs">
                        <div className="overflow-x-auto">
                            <table className="w-full border-collapse text-left text-base">
                                <thead className="border-b border-slate-200 bg-slate-100 text-xs font-bold uppercase tracking-wide text-slate-700">
                                    <tr>
                                        <th scope="col" className="px-5 py-3.5">Student</th>
                                        <th scope="col" className="px-5 py-3.5">Current Status</th>
                                        <th scope="col" className="px-5 py-3.5">Action</th>
                                    </tr>
                                </thead>
                                <tbody className="divide-y divide-slate-200">
                                    {loadingRegister ? (
                                        <tr>
                                            <td colSpan={3} className="px-5 py-8 text-center text-slate-500">Loading class register...</td>
                                        </tr>
                                    ) : !register || register.records.length === 0 ? (
                                        <tr>
                                            <td colSpan={3} className="px-5 py-8 text-center text-slate-500">No attendance records found for this session.</td>
                                        </tr>
                                    ) : (
                                        register.records.map((entry) => {
                                            const isSelected = entry.attendanceRecordId === selectedRecordId;   //record is open
                                            return (
                                                <tr key={entry.attendanceRecordId} className={isSelected ? 'bg-sky-50/70' : 'hover:bg-slate-50'}>
                                                    <td className="px-5 py-4 font-medium text-slate-900">
                                                        {entry.studentFullName}{' '}
                                                        <span className="font-normal text-slate-600">
                                                            ({entry.studentUniversityId})
                                                        </span>
                                                    </td>
                                                    <td className="px-5 py-4"><AttendanceStatusBadge status={entry.status}/></td>
                                                    <td className="px-5 py-4">
                                                        <div className="flex flex-wrap gap-2.5">
                                                            <button type="button" onClick={() => openPanel(entry, 'override')} className="cursor-pointer rounded-md border border-slate-300 bg-white px-3.5 py-1.5 text-sm font-semibold text-slate-800 hover:bg-slate-100 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-sky-700">
                                                                Override
                                                            </button>
                                                            <button type="button" onClick={() => openPanel(entry, 'history')} className="cursor-pointer rounded-md border border-slate-300 bg-white px-3.5 py-1.5 text-sm font-semibold text-slate-800 hover:bg-slate-100 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-sky-700">
                                                                History
                                                            </button>
                                                        </div>
                                                    </td>
                                                </tr>
                                            );
                                        })
                                    )}
                                </tbody>
                            </table>
                        </div>
                    </section>
                </div>

                <aside className="rounded-lg border border-slate-200 bg-white p-6 shadow-xs lg:col-span-5">
                    {!selectedEntry ? (
                        <div className="py-10 text-center text-base text-slate-600">
                            Select <span className="font-semibold text-slate-800">Override</span> to amend a
                            student's attendance record, or{' '}
                            <span className="font-semibold text-slate-800">History</span> to inspect their
                            immutable audit log.
                        </div>
                    ) : (
                        <div>
                            <div className="mb-4">
                                <div>
                                    <h2 className="text-xl font-bold text-slate-900">
                                        {panelMode === 'override' ? 'Override' : 'History'}: {selectedEntry.studentFullName}
                                    </h2>
                                    <div className="mt-1.5 flex items-center gap-2 text-base text-slate-700">
                                        <span>Current Status:</span>
                                        <AttendanceStatusBadge status={selectedEntry.status}/>
                                    </div>
                                </div>
                            </div>

                            {panelError && (
                                <div role="alert" className="mb-4 flex items-center gap-2 rounded-md border border-red-300 bg-red-50 px-3.5 py-2.5 text-sm font-medium text-red-900">
                                    ⚠︎ {panelError}
                                </div>
                            )}

                            {panelMode === 'override' && (
                                <form onSubmit={handleSaveOverride} noValidate className="space-y-4 border-b border-slate-200 pb-5">
                                    <div>
                                        <div className="mb-1.5 flex items-center gap-2">
                                            <label htmlFor="new-status-select" className="text-base font-semibold text-slate-800">
                                                New Status <span className="text-red-700">*</span>
                                            </label>
                                            <InfoTooltip label="Permitted attendance status rules" text="Only permitted attendance statuses can be selected. Completed sessions cannot be reset to Not Recorded."/>
                                        </div>
                                        <select
                                            id="new-status-select"
                                            value={newStatus}
                                            aria-invalid={Boolean(fieldErrors.status)}
                                            onChange={(e) => {
                                                setNewStatus(e.target.value as OverridableStatus | '');
                                                if (fieldErrors.status) {
                                                    setFieldErrors((prev) => ({ ...prev, status: undefined }));
                                                }
                                            }}
                                            className={`w-full rounded-md border px-3.5 py-2.5 text-base text-slate-900 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-sky-700 ${
                                                fieldErrors.status ? 'border-red-600 bg-red-50/40' : 'border-slate-400 bg-white'
                                            }`}
                                        >
                                            <option value="">Select new status...</option>
                                            {Object.entries(STATUS_LABELS).filter(([value]) => value !== 'NotRecorded').map(([value, label]) => (
                                                    <option key={value} value={value}>
                                                        {label}
                                                    </option>
                                                ))}
                                        </select>
                                        {fieldErrors.status && (
                                            <p role="alert" className="mt-1.5 text-sm font-medium text-red-800">
                                                {fieldErrors.status}
                                            </p>
                                        )}
                                    </div>

                                    <div>
                                        <div className="mb-1.5 flex items-center gap-2">
                                            <label htmlFor="reason-select" className="text-base font-semibold text-slate-800">
                                                Correction Reason <span className="text-red-700">*</span>
                                            </label>
                                            <InfoTooltip label="Correction reason audit rules" text="Every manual override must record a reason for the immutable audit trail. Selecting 'Other' requires a written explanation."/>
                                        </div>
                                        <select
                                            id="reason-select"
                                            value={reasonCategory}
                                            aria-invalid={Boolean(fieldErrors.reason)}
                                            onChange={(e) => {
                                                const val = e.target.value as OverrideReasonCategory | '';
                                                setReasonCategory(val);
                                                setFieldErrors((prev) => ({
                                                    ...prev,
                                                    reason: undefined,
                                                    explanation: val === 'Other' ? prev.explanation : undefined,    //all allowed bar other (retains error)
                                                }));
                                            }}
                                            className={`w-full rounded-md border px-3.5 py-2.5 text-base text-slate-900 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-sky-700 ${
                                                fieldErrors.reason ? 'border-red-600 bg-red-50/40' : 'border-slate-400 bg-white'
                                            }`}
                                        >
                                            <option value="">Select correction reason...</option>
                                            {Object.entries(REASON_LABELS).map(([value, label]) => (
                                                <option key={value} value={value}>
                                                    {label}
                                                </option>
                                            ))}
                                        </select>
                                        {fieldErrors.reason && (
                                            <p role="alert" className="mt-1.5 text-sm font-medium text-red-800">
                                                {fieldErrors.reason}
                                            </p>
                                        )}
                                    </div>

                                    <div>
                                        <div className="mb-1.5 flex items-center gap-2">
                                            <label htmlFor="explanation-input" className="text-base font-semibold text-slate-800">
                                                Explanation{' '}
                                                {reasonCategory === 'Other' && <span className="text-red-700">*</span>}
                                            </label>
                                            <InfoTooltip label="Explanation requirement information" text="Optional for standard reasons, but mandatory whenever 'Other' is selected."/>
                                        </div>
                                        <textarea
                                            id="explanation-input"
                                            rows={3}
                                            placeholder={reasonCategory === 'Other' ? 'Provide a brief reason for this override' : "Optional notes (required if 'Other' is selected)"}
                                            value={explanation}
                                            aria-invalid={Boolean(fieldErrors.explanation)}
                                            onChange={(e) => {
                                                setExplanation(e.target.value);
                                                if (fieldErrors.explanation && e.target.value.trim()) {     //on keystroke
                                                    setFieldErrors((prev) => ({ ...prev, explanation: undefined }));
                                                }
                                            }}
                                            className={`w-full rounded-md border px-3.5 py-2.5 text-base text-slate-900 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-sky-700 ${
                                                fieldErrors.explanation ? 'border-red-600 bg-red-50/40' : 'border-slate-400 bg-white'
                                            }`}
                                        />
                                        <p role={fieldErrors.explanation ? 'alert' : undefined} className={`mt-1.5 text-sm ${
                                                fieldErrors.explanation ? 'font-medium text-red-800' : 'text-slate-600'
                                            }`}
                                        >
                                            {"Explanation is required when 'Other' is selected"} {/*same strings here (redundant pulling from fieldErrors)*/}
                                        </p>
                                    </div>

                                    <div className="flex justify-end gap-2.5 pt-1">
                                        <button type="button" onClick={closePanel} className="cursor-pointer rounded-md border border-slate-300 bg-white px-4 py-2 text-base font-semibold text-slate-700 hover:bg-slate-100 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-sky-700">
                                            Cancel
                                        </button>
                                        <button type="submit" disabled={saving} className="cursor-pointer rounded-md bg-sky-900 px-5 py-2 text-base font-semibold text-white hover:bg-sky-950 disabled:cursor-not-allowed disabled:opacity-60 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-sky-700">
                                            {saving ? 'Saving...' : 'Save Override'}
                                        </button>
                                    </div>
                                </form>
                            )}

                            <div className='pt-3'>
                                <div className="mb-3 flex items-center justify-between">
                                    <h3 className="text-base font-bold text-slate-900">Change History (Audit Log)</h3>
                                    {panelMode === 'history' && (
                                        <button type="button" onClick={closePanel} className="cursor-pointer text-sm font-semibold text-slate-600 underline hover:text-slate-900">
                                            Close
                                        </button>
                                    )}
                                </div>

                                {loadingAudit ? (
                                    <p className="text-sm text-slate-500">Loading audit history...</p>
                                ) : auditLogs.length === 0 ? (
                                    <p className="rounded-md border border-slate-200 bg-slate-50 px-3.5 py-3 text-sm text-slate-600">
                                        No manual overrides recorded for this attendance entry.
                                    </p>
                                ) : (
                                    <ul className="space-y-3">
                                        {auditLogs.map((log) => (
                                            <li key={log.auditLogId} className="rounded-md border border-slate-200 bg-slate-50 px-4 py-3 text-sm">
                                                <div className="font-semibold text-slate-900">
                                                    {AUDIT_DATE_FORMATTER.format(new Date(log.changedAt))} |{' '}
                                                    {STATUS_LABELS[log.previousStatus]} → {STATUS_LABELS[log.newStatus]}
                                                </div>
                                                <div className="mt-0.5 text-slate-700">{log.changedByName}</div>
                                                <div className="mt-0.5 text-slate-600">
                                                    {REASON_LABELS[log.reasonCategory]}{log.reasonExplanation ? `: ${log.reasonExplanation}` : ''}
                                                </div>
                                            </li>
                                        ))}
                                    </ul>
                                )}
                            </div>
                        </div>
                    )}
                </aside>
            </div>
        </main>
    );
}