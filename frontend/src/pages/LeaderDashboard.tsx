import { useEffect, useState, type SubmitEvent } from 'react';
import { ApiError, getLeaderModules, getModuleReport } from '../api/amsApi';
import { InfoTooltip } from '../components/InfoToolTip';
import { ComplianceBadge, EscalationBadge } from '../components/StatusBadge';
import type { AuthSession, ModuleDto, ModuleReportDto, ReportFilterParams } from '../types/ams';

interface LeaderDashboardProps {
    session: AuthSession;
    onUnauthorised: () => void;
}

const EMPTY_FILTERS: ReportFilterParams = {
    studentSearch: '',
    teachingGroupId: '',
    fromDate: '',
    toDate: '',
    complianceStatus: '',
    escalationStatus: '',
};

export function LeaderDashboard({ session, onUnauthorised }: LeaderDashboardProps) {
    const [modules, setModules] = useState<ModuleDto[]>([]);
    const [selectedModuleId, setSelectedModuleId] = useState('');

    const [draftFilters, setDraftFilters] = useState<ReportFilterParams>(EMPTY_FILTERS);    //pre fetch
    const [appliedFilters, setAppliedFilters] = useState<ReportFilterParams>(EMPTY_FILTERS);
    const [dateError, setDateError] = useState<string | null>(null);

    const [report, setReport] = useState<ModuleReportDto | null>(null);
    const [loadingReport, setLoadingReport] = useState(false);
    const [pageError, setPageError] = useState<string | null>(null);    //seperate of 401 errors

    useEffect(() => {
        let cancelled = false;

        async function loadModules() {
            try {
                const data = await getLeaderModules(session.token);
                if (cancelled) return;
                setModules(data);
                if (data.length > 0) {
                    setSelectedModuleId(data[0].moduleOccurrenceId);
                }
            } catch (err) {
                if (cancelled) return;
                if (err instanceof ApiError && err.status === 401) {
                    onUnauthorised();
                    return;
                }
                setPageError(err instanceof Error ? err.message : 'Failed to load led modules.');
            }
        }

        void loadModules();
        return () => {        //fallback for dependency change mid fetch
            cancelled = true;
        };
    }, [session.token, onUnauthorised]);    //load once (unchanged during login)

    useEffect(() => {
        if (!selectedModuleId) return;
        let cancelled = false;

        async function loadReport() {
            setLoadingReport(true);
            setPageError(null);
            try {
                const data = await getModuleReport(selectedModuleId, appliedFilters, session.token);
                if (cancelled) return;
                setReport(data);
                if (!appliedFilters.fromDate || !appliedFilters.toDate) {   //prefill dates
                    setDraftFilters((prev) => ({
                        ...prev,
                        fromDate: appliedFilters.fromDate || data.earliestSessionDate || '',
                        toDate: appliedFilters.toDate || data.latestSessionDate || '',
                    }));
                }
            } catch (err) {
                if (cancelled) return;
                if (err instanceof ApiError && err.status === 401) {
                    onUnauthorised();
                    return;
                }
                setPageError(
                    err instanceof Error ? err.message : 'Failed to load module attendance report.',
                );
            } finally {
                if (!cancelled) setLoadingReport(false);    //switching mid fetch doesnt reset
            }
        }

        void loadReport();
        return () => {
            cancelled = true;
        };
    }, [selectedModuleId, appliedFilters, session.token, onUnauthorised]);

    const minSessionDate = report?.earliestSessionDate ?? undefined;
    const maxSessionDate = report?.latestSessionDate ?? undefined;

    //clamps to avoid invalid ranges when filtering dates (from>to date)
    const fromMaxDate = (draftFilters.toDate && (!maxSessionDate || draftFilters.toDate < maxSessionDate)) ? draftFilters.toDate : maxSessionDate;
    const toMinDate = (draftFilters.fromDate && (!minSessionDate || draftFilters.fromDate > minSessionDate)) ? draftFilters.fromDate : minSessionDate;

    function handleModuleChange(nextModuleId: string) {
        setSelectedModuleId(nextModuleId);
        setDraftFilters(EMPTY_FILTERS);
        setAppliedFilters(EMPTY_FILTERS);
        setDateError(null);
        setPageError(null);
    }

    function handleApplyFilters(event: SubmitEvent<HTMLFormElement>) {
        event.preventDefault();

        //manually typing to bypass calendar picker
        if (draftFilters.fromDate && draftFilters.toDate && draftFilters.fromDate > draftFilters.toDate) {
            setDateError('From date cannot be later than To date.');
            return;
        }

        setDateError(null);
        setAppliedFilters({ ...draftFilters });
    }

    function handleResetFilters() {
        setDraftFilters({       //prefill dates
            ...EMPTY_FILTERS,
            fromDate: minSessionDate ?? '',
            toDate: maxSessionDate ?? '',
        });
        setAppliedFilters(EMPTY_FILTERS);
        setDateError(null);
        setPageError(null);
    }

    const summary = report?.summary;

    return (
        <main className="mx-auto w-full max-w-[105rem] px-6 py-7 lg:px-10">
            <h1 className="mb-5 text-3xl font-bold text-slate-900">Module Attendance Report</h1>

            <div className="mb-5 flex flex-wrap items-center gap-3">
                <label htmlFor="module-select" className="text-base font-semibold text-slate-800">
                    Led Module:
                </label>
                <select
                    id="module-select"
                    value={selectedModuleId}
                    disabled={modules.length === 0}
                    onChange={(e) => handleModuleChange(e.target.value)}
                    className="min-w-96 rounded-md border border-slate-400 bg-white px-3.5 py-2.5 text-base text-slate-900 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-sky-700"
                >
                    {modules.length === 0 ? (
                        <option value="">No led modules available</option>
                    ) : (
                        modules.map((m) => (
                            <option key={m.moduleOccurrenceId} value={m.moduleOccurrenceId}>
                                {m.moduleCode} - {m.moduleTitle} ({m.academicYear})
                            </option>
                        ))
                    )}
                </select>
            </div>
            
            <form onSubmit={handleApplyFilters} noValidate className="mb-6 rounded-lg border border-slate-200 bg-white p-5 shadow-xs">
                <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-6">
                    <div className="flex flex-col gap-1.5">
                        <label htmlFor="filter-search" className="text-sm font-semibold text-slate-700">
                            Search Name / ID
                        </label>
                        <input
                            id="filter-search"
                            type="text"
                            placeholder="e.g. Alice or C00368"
                            value={draftFilters.studentSearch}
                            onChange={(e) =>
                                setDraftFilters((prev) => ({ ...prev, studentSearch: e.target.value }))
                            }
                            className="rounded-md border border-slate-400 bg-white px-3 py-2 text-base text-slate-900 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-sky-700"
                        />
                    </div>

                    <div className="flex flex-col gap-1.5">
                        <label htmlFor="filter-group" className="text-sm font-semibold text-slate-700">
                            Group
                        </label>
                        <select
                            id="filter-group"
                            value={draftFilters.teachingGroupId}
                            onChange={(e) =>
                                setDraftFilters((prev) => ({ ...prev, teachingGroupId: e.target.value }))
                            }
                            className="rounded-md border border-slate-400 bg-white px-3 py-2 text-base text-slate-900 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-sky-700"
                        >
                            <option value="">All</option>
                            {report?.teachingGroups.map((g) => (
                                <option key={g.teachingGroupId} value={g.teachingGroupId}>
                                    {g.groupName}
                                </option>
                            ))}
                        </select>
                    </div>

                    <div className="flex flex-col gap-1.5">
                        <label htmlFor="filter-from" className="text-sm font-semibold text-slate-700">
                            Date From
                        </label>
                        <input
                            id="filter-from"
                            type="date"
                            min={minSessionDate}
                            max={fromMaxDate}
                            value={draftFilters.fromDate}
                            aria-invalid={Boolean(dateError)}   //screen reader
                            onChange={(e) =>{
                                setDraftFilters((prev) => ({ ...prev, fromDate: e.target.value }))
                                if (dateError) setDateError(null);  //clear error if changed
                            }}
                            className={`rounded-md border px-3 py-2 text-base text-slate-900 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-sky-700 ${
                                dateError ? 'border-red-600 bg-red-50/40' : 'border-slate-400 bg-white'
                            }`}
                        />
                    </div>

                    <div className="flex flex-col gap-1.5">
                        <label htmlFor="filter-to" className="text-sm font-semibold text-slate-700">
                            Date To
                        </label>
                        <input
                            id="filter-to"
                            type="date"
                            min={toMinDate}
                            max={maxSessionDate}
                            value={draftFilters.toDate}
                            aria-invalid={Boolean(dateError)}
                            onChange={(e) =>{
                                setDraftFilters((prev) => ({ ...prev, toDate: e.target.value }))
                                if (dateError) setDateError(null);
                            }}
                            className={`rounded-md border px-3 py-2 text-base text-slate-900 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-sky-700 ${
                                dateError ? 'border-red-600 bg-red-50/40' : 'border-slate-400 bg-white'
                            }`}
                        />
                    </div>

                    <div className="flex flex-col gap-1.5">
                        <label htmlFor="filter-compliance" className="text-sm font-semibold text-slate-700">
                            Compliance
                        </label>
                        <select
                            id="filter-compliance"
                            value={draftFilters.complianceStatus}
                            onChange={(e) =>
                                setDraftFilters((prev) => ({ ...prev, complianceStatus: e.target.value }))
                            }
                            className="rounded-md border border-slate-400 bg-white px-3 py-2 text-base text-slate-900 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-sky-700"
                        >
                            <option value="">All</option>
                            <option value="Compliant">Compliant</option>
                            <option value="NonCompliant">Non-Compliant</option>
                        </select>
                    </div>

                    <div className="flex flex-col gap-1.5">
                        <label htmlFor="filter-escalation" className="text-sm font-semibold text-slate-700">
                            Escalation
                        </label>
                        <select
                            id="filter-escalation"
                            value={draftFilters.escalationStatus}
                            onChange={(e) =>
                                setDraftFilters((prev) => ({ ...prev, escalationStatus: e.target.value }))
                            }
                            className="rounded-md border border-slate-400 bg-white px-3 py-2 text-base text-slate-900 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-sky-700"
                        >
                            <option value="">All</option>
                            <option value="Escalated">Escalated</option>
                            <option value="None">None</option>
                        </select>
                    </div>
                </div>

                <div className="mt-4 flex flex-wrap items-center justify-between gap-2">
                    <div>
                        {dateError && (
                            <p role="alert" className="text-sm font-semibold text-red-800">
                                ⚠︎ {dateError}
                            </p>
                        )}
                    </div>
                    <div className="flex gap-2.5">
                        <button type="submit" disabled={loadingReport} className="cursor-pointer rounded-md bg-sky-900 px-5 py-2 text-base font-semibold text-white hover:bg-sky-950 disabled:cursor-not-allowed disabled:opacity-60 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-sky-700">
                            Apply
                        </button>
                        <button type="button" onClick={handleResetFilters} className="cursor-pointer rounded-md border border-slate-300 bg-white px-4 py-2 text-base font-semibold text-slate-700 hover:bg-slate-100 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-sky-700">
                            Reset
                        </button>
                    </div>
                </div>
            </form>

            {pageError && (
                <div role="alert" className="mb-5 flex items-center gap-2.5 rounded-md border border-red-300 bg-red-50 px-4 py-3 text-base font-medium text-red-900">
                    ⚠︎ {pageError}
                </div>
            )}

            <section className="mb-6 grid grid-cols-1 gap-5 sm:grid-cols-2 lg:grid-cols-4">
                <div className="rounded-lg border border-slate-200 bg-white p-5 shadow-xs">
                    <div className="text-sm font-semibold text-slate-600">Mean Attendance:</div>
                    <div className="mt-1.5 text-3xl font-bold text-slate-900">
                        {summary ? `${summary.meanAttendancePercentage}%` : '—'}
                    </div>
                </div>

                <div className="rounded-lg border border-slate-200 bg-white p-5 shadow-xs">
                    <div className="text-sm font-semibold text-emerald-900">
                        ✓ Compliant (&gt;=75%):
                    </div>
                    <div className="mt-1.5 text-3xl font-bold text-slate-900">
                        {summary ? `${summary.compliantCount} (${summary.compliantPercentage}%)` : '—'}
                    </div>
                </div>

                <div className="rounded-lg border border-slate-200 bg-white p-5 shadow-xs">
                    <div className="text-sm font-semibold text-red-900">
                        ! Non-Compliant (&lt;75%):
                    </div>
                    <div className="mt-1.5 text-3xl font-bold text-slate-900">
                        {summary ? `${summary.nonCompliantCount} (${summary.nonCompliantPercentage}%)` : '—'}
                    </div>
                </div>

                <div className="rounded-lg border border-slate-200 bg-white p-5 shadow-xs">
                    <div className="text-sm font-semibold text-amber-950">
                        ⚠︎ Escalated (2+ wks):
                    </div>
                    <div className="mt-1.5 text-3xl font-bold text-slate-900">
                        {summary ? `${summary.escalatedCount} (${summary.escalatedPercentage}%)` : '—'}
                    </div>
                </div>
            </section>

            <section className="rounded-lg border border-slate-200 bg-white shadow-xs">
                <div className="overflow-x-auto md:overflow-visible">
                    <table className="w-full border-collapse text-left text-base">
                        <thead className="border-b border-slate-200 bg-slate-100 text-xs font-bold uppercase tracking-wide text-slate-700">
                            <tr>
                                <th scope="col" className="rounded-tl-lg px-5 py-3.5">Student</th>
                                <th scope="col" className="px-5 py-3.5">
                                    <span className="inline-flex items-center gap-1.5">
                                        <span>Attendance %</span>
                                        <InfoTooltip label="Attendance percentage formula" text="Calculated as (Present + Late Arrival + Left Early) / (Attended + Absent) x 100. Authorised Absences and Not Recorded sessions are excluded."/>
                                    </span>
                                </th>
                                <th scope="col" className="px-5 py-3.5">
                                    <span className="inline-flex items-center gap-1.5">
                                        <span>Totals (P/AB/AA/L/LE)</span>
                                        <InfoTooltip label="Attendance status abbreviation key" text="P = Present, AB = Absent, AA = Authorised Absence, L = Late Arrival, LE = Left Early."/>
                                    </span>
                                </th>
                                <th scope="col" className="px-5 py-3.5">Consec. Absent</th>
                                <th scope="col" className="px-5 py-3.5">Compliance</th>
                                <th scope="col" className="rounded-tr-lg px-5 py-3.5">Escalation</th>
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-slate-200">
                            {loadingReport ? (
                                <tr>
                                    <td colSpan={6} className="px-5 py-8 text-center text-slate-500">Generating module attendance report...</td>
                                </tr>
                            ) : (
                                report?.students.map((row) => (
                                    <tr key={row.studentId} className="hover:bg-slate-50">
                                        <td className="px-5 py-4 font-medium text-slate-900">
                                            {row.fullName}{' '}
                                            <span className="font-normal text-slate-600">({row.universityId})</span>
                                        </td>
                                        <td className="px-5 py-4 font-semibold text-slate-900">{row.attendancePercentage}%</td>
                                        <td className="px-5 py-4 font-mono text-sm text-slate-800">{row.presentCount}/{row.absentCount}/{row.authorisedAbsenceCount}/{row.lateArrivalCount}/{row.leftEarlyCount}</td>
                                        <td className="px-5 py-4 text-slate-800">{row.consecutiveAbsentWeeks} {row.consecutiveAbsentWeeks === 1 ? 'wk' : 'wks'}</td>
                                        <td className="px-5 py-4"><ComplianceBadge compliant={row.compliant}/></td>
                                        <td className="px-5 py-4"><EscalationBadge escalated={row.escalated}/></td>
                                    </tr>
                                ))
                            )}
                        </tbody>
                    </table>
                </div>
            </section>

            {!loadingReport && report && report.students.length === 0 && (
                <div role="status" className="mt-5 flex flex-wrap items-center justify-between gap-3 rounded-lg border border-dashed border-slate-400 bg-white px-5 py-4 text-base text-slate-800">
                    <span className="flex items-center gap-2.5 font-medium">
                        <span className="inline-flex h-5 w-5 items-center justify-center rounded-full bg-sky-700 text-white text-xs font-bold">
                            i
                        </span>
                        No matching attendance records found for the selected filters
                    </span>
                    <button type="button" onClick={handleResetFilters} className="cursor-pointer rounded-md border border-slate-400 bg-slate-50 px-4 py-2 text-sm font-semibold text-slate-900 hover:bg-slate-100 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-sky-700">
                        Reset Filters
                    </button>
                </div>
            )}
        </main>
    );
}