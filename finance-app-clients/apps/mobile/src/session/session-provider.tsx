import type { Credentials, UserProfile, UserRegistration } from '@finance/api-client';
import { useQueryClient } from '@tanstack/react-query';
import { createContext, useCallback, useContext, useEffect, useMemo, useState, type ReactNode } from 'react';
import { onSessionExpired, services } from '../composition';

type SessionState =
	| { readonly status: 'loading' }
	| { readonly status: 'signedOut' }
	| { readonly status: 'signedIn'; readonly user: UserProfile };

interface SessionApi {
	readonly state: SessionState;
	signIn(credentials: Credentials): Promise<void>;
	register(registration: UserRegistration): Promise<void>;
	signOut(): Promise<void>;
}

const SessionContext = createContext<SessionApi | undefined>(undefined);

export function SessionProvider({ children }: { readonly children: ReactNode }) {
	const queryClient = useQueryClient();
	const [state, setState] = useState<SessionState>({ status: 'loading' });

	const signOut = useCallback(async () => {
		await services.tokenStore.clear();
		queryClient.clear();
		setState({ status: 'signedOut' });
	}, [queryClient]);

	// Restore the session from the stored token; a rejected token means signed out.
	useEffect(() => {
		let cancelled = false;
		(async () => {
			const token = await services.tokenStore.get();
			if (token === null) return setState({ status: 'signedOut' });
			try {
				const user = await services.auth.getProfile();
				if (!cancelled) setState({ status: 'signedIn', user });
			} catch {
				if (!cancelled) await signOut();
			}
		})();
		return () => {
			cancelled = true;
		};
	}, [signOut]);

	// A 401 on an authenticated request means the token expired or was revoked.
	useEffect(() => onSessionExpired(() => void signOut()), [signOut]);

	const signIn = useCallback(async (credentials: Credentials) => {
		const session = await services.auth.signIn(credentials);
		await services.tokenStore.set(session.token);
		setState({ status: 'signedIn', user: session.user });
	}, []);

	const register = useCallback(
		async (registration: UserRegistration) => {
			await services.auth.register(registration);
			await signIn({ identifier: registration.userName, password: registration.password });
		},
		[signIn],
	);

	const value = useMemo(() => ({ state, signIn, register, signOut }), [state, signIn, register, signOut]);
	return <SessionContext.Provider value={value}>{children}</SessionContext.Provider>;
}

export function useSession(): SessionApi {
	const context = useContext(SessionContext);
	if (context === undefined) throw new Error('useSession must be used inside SessionProvider.');
	return context;
}
