import type { AttendanceStatus } from '../types/ams';
import { STATUS_LABELS } from '../types/ams';

const ATTENDANCE_STYLES: Record<AttendanceStatus, { icon: string; classes: string }> = {
    Present: {
        icon: '✓',
        classes: 'border-emerald-300 bg-emerald-50 text-emerald-900',
    },
    Absent: {
        icon: '✕',
        classes: 'border-red-300 bg-red-50 text-red-900',
    },
    LateArrival: {
        icon: '◔',
        classes: 'border-amber-400 bg-amber-50 text-amber-950',
    },
    LeftEarly: {
        icon: '◷',
        classes: 'border-amber-400 bg-amber-50 text-amber-950',
    },
    AuthorisedAbsence: {
        icon: '○',
        classes: 'border-sky-300 bg-sky-50 text-sky-900',
    },
    NotRecorded: {
        icon: '-',
        classes: 'border-slate-300 bg-slate-100 text-slate-700',
    },
};

//tutor dashboard
export function AttendanceStatusBadge({ status }: { status: AttendanceStatus }) {
    const style = ATTENDANCE_STYLES[status];

    return (
        <span className={`inline-flex items-center whitespace-nowrap rounded-full border px-2.5 py-0.5 text-xs font-semibold ${style.classes}`}>
            {style.icon} {STATUS_LABELS[status]}
        </span>
    );
}

//module report table
export function ComplianceBadge({ compliant }: { compliant: boolean }) {
    return compliant ? (
        <span className="inline-flex items-center whitespace-nowrap rounded-full border border-emerald-300 bg-emerald-50 px-2.5 py-0.5 text-xs font-semibold text-emerald-900">
            ✓ Compliant
        </span>
    ) : (
        <span className="inline-flex items-center whitespace-nowrap rounded-full border border-red-300 bg-red-50 px-2.5 py-0.5 text-xs font-semibold text-red-900">
            ! Non-Compliant
        </span>
    );
}

export function EscalationBadge({ escalated }: { escalated: boolean }) {
    return escalated ? (
        <span className="inline-flex items-center whitespace-nowrap rounded-full border border-amber-400 bg-amber-50 px-2.5 py-0.5 text-xs font-semibold text-amber-950">
            ⚠︎ Escalated
        </span>
    ) : (
        <span className="inline-flex items-center whitespace-nowrap rounded-full border border-slate-300 bg-slate-100 px-2.5 py-0.5 text-xs font-semibold text-slate-700">
            - None
        </span>
    );
}