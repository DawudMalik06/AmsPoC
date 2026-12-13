import { useId, useState } from 'react';

interface InfoTooltipProps {
    label: string;
    text: string;
}

export function InfoTooltip({ label, text }: InfoTooltipProps) {
    const [open, setOpen] = useState(false);
    const tooltipId = useId();  //multiple tooltips on some pages

    return (
        <span className="relative inline-flex items-center" onMouseEnter={() => setOpen(true)} onMouseLeave={() => setOpen(false)}>
            <button
                type="button"
                aria-label={label}  //for screenreades (accessibility (wireframe points))
                aria-expanded={open}
                aria-describedby={open ? tooltipId : undefined}
                onClick={() => setOpen((prev) => !prev)}
                onFocus={() => setOpen(true)}   //keyboard only
                onBlur={() => setOpen(false)}
                className="inline-flex h-5 w-5 cursor-pointer items-center justify-center rounded-full border border-sky-800 bg-white text-xs font-bold leading-none text-sky-900 normal-case hover:bg-sky-50 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-sky-700"
            >
                i
            </button>
            {open && (
                <span id={tooltipId} role="tooltip" className="pointer-events-none absolute bottom-full left-1/2 z-50 mb-2 w-64 -translate-x-1/2 rounded-md bg-slate-900 px-3 py-2 text-left text-xs font-normal leading-relaxed tracking-normal normal-case text-white shadow-lg">
                    {text}
                </span>
            )}
        </span>
    );
}