import { useCallback, useState } from 'react';
import { Header } from './components/Header';
import { LeaderDashboard } from './pages/LeaderDashboard';
import { LoginPage } from './pages/LoginPage';
import { TutorDashboard } from './pages/TutorDashboard';
import type { AuthSession } from './types/ams';

export default function App() {
    const [session, setSession] = useState<AuthSession | null>(null);
    const [sessionMessage, setSessionMessage] = useState<string | null>(null);

    const handleLoginSuccess = useCallback((nextSession: AuthSession) => {
        setSession(nextSession);
        setSessionMessage(null);
    }, []);

    const handleSignOut = useCallback(() => {
        setSession(null);
        setSessionMessage(null);
    }, []);

    const handleUnauthorised = useCallback(() => {
        setSession(null);
        setSessionMessage('Your session has expired. Please sign in again.');
    }, []);

    if (!session) return (<LoginPage sessionMessage={sessionMessage} onLoginSuccess={handleLoginSuccess}/>);

    return (
        <div className="min-h-screen bg-slate-50">
            <Header session={session} onSignOut={handleSignOut}/>
            {session.roleName === 'Tutor' ? (       //(only) other is ModuleLeader (PoC) 
                <TutorDashboard session={session} onUnauthorised={handleUnauthorised}/>
                ) : (
                <LeaderDashboard session={session} onUnauthorised={handleUnauthorised}/>
            )}
        </div>
    );
}