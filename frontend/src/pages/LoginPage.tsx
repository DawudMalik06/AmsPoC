import { useState, type SubmitEvent } from 'react';
import { ApiError, login } from '../api/amsApi';
import { InfoTooltip } from '../components/InfoToolTip';
import type { AuthSession } from '../types/ams';

interface LoginPageProps {
    sessionMessage: string | null;
    onLoginSuccess: (session: AuthSession) => void;
}

const EMAIL_PATTERN = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;

export function LoginPage({ sessionMessage, onLoginSuccess }: LoginPageProps) {
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const [showPassword, setShowPassword] = useState(false);
    const [showHelp, setShowHelp] = useState(false);

    const [emailError, setEmailError] = useState<string | null>(null);
    const [passwordError, setPasswordError] = useState<string | null>(null);
    const [authError, setAuthError] = useState<string | null>(null);
    const [submitting, setSubmitting] = useState(false);

    function validateEmail(value: string): string | null {
        return EMAIL_PATTERN.test(value.trim()) ? null : 'Enter a valid university email address';
    }

    function validatePassword(value: string): string | null {
        return value ? null : 'Enter your password';
    }

    async function handleSubmit(event: SubmitEvent<HTMLFormElement>) {
        event.preventDefault();   //https://stackoverflow.com/questions/19454310/stop-form-refreshing-page-on-submit
        setAuthError(null);

        const nextEmailError = validateEmail(email);
        const nextPasswordError = validatePassword(password);
        setEmailError(nextEmailError);
        setPasswordError(nextPasswordError);

        if (nextEmailError || nextPasswordError) return;

        setSubmitting(true);
        try {
            const session = await login(email.trim(), password);
            onLoginSuccess(session);
        } catch (err) {
            if (err instanceof ApiError && err.status === 401) {
                setAuthError('Invalid Credentials. Please Try Again.');
            } else {
                setAuthError(err instanceof Error ? err.message : 'Sign-in failed.');
            }
        } finally {
            setSubmitting(false);
        }
    }

    return (
        <main className="flex min-h-screen flex-col items-center justify-center px-6 py-12">
            <h1 className="mb-8 text-center text-4xl font-bold tracking-tight text-sky-950">
                Attendance Monitoring System
            </h1>

            <section className="w-full max-w-lg rounded-xl border border-slate-200 bg-white p-9 shadow-sm">
                <h2 className="mb-6 text-center text-2xl font-semibold text-slate-900">
                    Staff Sign In
                </h2>

                {/*on JWT expiry*/}
                {sessionMessage && !authError && (
                    <div role="status" className="mb-5 flex items-center gap-2.5 rounded-md border border-sky-300 bg-sky-50 px-4 py-3 text-base font-medium text-sky-900">
                        <span className="inline-flex h-5 w-5 shrink-0 items-center justify-center rounded-full bg-sky-700 text-white text-xs font-bold">
                            i
                        </span>
                        {sessionMessage}
                    </div>
                )}

                {authError && (
                    <div role="alert" className="mb-5 flex items-center gap-2.5 rounded-md border border-dashed border-red-400 bg-red-50 px-4 py-3 text-base font-semibold text-red-900">
                        ⚠︎ {authError}
                    </div>
                )}

                <form onSubmit={(event) => handleSubmit(event)} noValidate className="space-y-5">
                    <div>
                        <div className="mb-1.5 flex items-center gap-2">
                            <label htmlFor="email-input" className="text-base font-semibold text-slate-800">
                                University Email <span className="text-red-700" aria-hidden="true">*</span>
                            </label>
                            <InfoTooltip label="University email format information" text="Sign in using your assigned staff email address" />
                        </div>
                        <input
                            id="email-input"
                            type="email"
                            placeholder="tutor@university.ac.uk"
                            value={email}     //controlled state
                            aria-required="true"
                            aria-invalid={Boolean(emailError)}
                            aria-describedby={emailError ? 'email-error' : undefined}
                            onChange={(event) => {setEmail(event.target.value);}}
                            className={`w-full rounded-md border px-3.5 py-2.5 text-base text-slate-900 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-sky-700 ${
                                emailError ? 'border-red-600 bg-red-50/40' : 'border-slate-400 bg-white'
                            }`}
                        />
                        {emailError && (
                            <p id="email-error" role="alert" className="mt-1.5 text-sm font-medium text-red-800">
                                {emailError}
                            </p>
                        )}
                    </div>

                    <div>
                        <div className="mb-1.5 flex items-center gap-2">
                            <label htmlFor="password-input" className="text-base font-semibold text-slate-800">
                                Password <span className="text-red-700" aria-hidden="true">*</span>
                            </label>
                            <InfoTooltip label="Password guidance" text="Enter your staff password. Passwords are case-sensitive." />
                        </div>
                        <div className="flex gap-2.5">
                            <input
                                id="password-input"
                                type={showPassword ? 'text' : 'password'}
                                value={password}
                                aria-required="true"
                                aria-invalid={Boolean(passwordError)}
                                aria-describedby={passwordError ? 'password-error' : undefined}
                                onChange={(event) => {setPassword(event.target.value);}}
                                className={`flex-1 rounded-md border px-3.5 py-2.5 text-base text-slate-900 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-sky-700 ${
                                    passwordError ? 'border-red-600 bg-red-50/40' : 'border-slate-400 bg-white'
                                }`}
                            />
                            <button
                                type="button"
                                onClick={() => setShowPassword((prev) => !prev)}
                                aria-label={showPassword ? 'Hide password' : 'Show password'}
                                className="cursor-pointer rounded-md border border-slate-400 bg-slate-50 px-4 py-2.5 text-sm font-semibold text-slate-800 hover:bg-slate-100 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-sky-700"
                            >
                                {showPassword ? 'Hide' : 'Show'}
                            </button>
                        </div>
                        {passwordError && (
                            <p id="password-error" role="alert" className="mt-1.5 text-sm font-medium text-red-800">
                                {passwordError}
                            </p>
                        )}
                    </div>

                    <button type="submit" disabled={submitting} className="w-full cursor-pointer rounded-md bg-sky-900 px-5 py-3 text-base font-semibold text-white hover:bg-sky-950 disabled:cursor-not-allowed disabled:opacity-60 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-sky-700">
                        {submitting ? 'Signing In...' : 'Sign In'}
                    </button>
                </form>

                <div className="mt-5 text-center">
                    <button type="button" aria-expanded={showHelp} onClick={() => setShowHelp((prev) => !prev)} className="cursor-pointer text-base font-medium text-sky-900 underline hover:text-sky-950 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-sky-700">
                        Need help signing in?
                    </button>
                </div>

                {showHelp && (
                    <div className="mt-4 rounded-md border border-slate-200 bg-slate-50 p-4 text-sm text-slate-700">
                        <p className="font-semibold text-slate-900">Staff Sign-In Support</p>
                        <p className="mt-1">
                            Use your university staff email and password for the AMS. Contact your system
                            administrator if your account or role allocation has not been configured.
                        </p>
                        <p className="mt-2.5 font-semibold text-slate-900">PoC Demo Accounts (Password123!):</p>
                        <ul className="mt-1 list-disc space-y-0.5 pl-5">
                            <li>Tutor: <span className="font-mono">j.stones@uni.ac.uk</span></li>
                            <li>Module Leader: <span className="font-mono">a.smith@uni.ac.uk</span></li>
                        </ul>
                    </div>
                )}
            </section>
        </main>
    );
}