import type { AuthSession } from '../types/ams';

interface HeaderProps {
    session: AuthSession;
    onSignOut: () => void;
}

export function Header({ session, onSignOut }: HeaderProps) {
    const isTutor = session.roleName === 'Tutor';
    const title = isTutor ? 'Tutor Dashboard' : 'Module Leader Dashboard';
    const roleLabel = isTutor ? 'Tutor' : 'Module Leader';

    return (
        <header className="border-b border-slate-200 bg-white py-4 shadow-xs">
            <div className="mx-auto flex w-full max-w-[105rem] flex-wrap items-center justify-between gap-4 px-6 lg:px-10">
                <div className="flex flex-wrap items-center gap-3 text-base sm:text-lg">
                    <span className="font-bold text-slate-900">{title}</span>
                    <span className="text-slate-300" aria-hidden="true">|</span>
                    <span className="font-medium text-slate-700">{session.fullName}</span>
                    <span className="rounded-md border border-black bg-gray-100 px-3 py-0.5 text-sm font-semibold text-slate-900">
                        {roleLabel}
                    </span>
                </div>
                <button type="button" onClick={onSignOut} className="cursor-pointer rounded px-3 py-1.5 text-base font-semibold text-sky-800 underline hover:bg-slate-100 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-sky-700">
                    Sign Out
                </button>
            </div>
        </header>
    );
}