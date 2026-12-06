import type { Credenciales, PerfilUsuario, RegistroUsuario } from '@finance/api-client';
import { useQueryClient } from '@tanstack/react-query';
import { createContext, useCallback, useContext, useEffect, useMemo, useState, type ReactNode } from 'react';
import { onSessionExpired, services } from '../composition';

type SessionState =
	| { readonly status: 'loading' }
	| { readonly status: 'signedOut' }
	| { readonly status: 'signedIn'; readonly usuario: PerfilUsuario };

interface SessionApi {
	readonly state: SessionState;
	iniciarSesion(credenciales: Credenciales): Promise<void>;
	registrar(registro: RegistroUsuario): Promise<void>;
	cerrarSesion(): Promise<void>;
}

const SessionContext = createContext<SessionApi | undefined>(undefined);

export function SessionProvider({ children }: { readonly children: ReactNode }) {
	const queryClient = useQueryClient();
	const [state, setState] = useState<SessionState>({ status: 'loading' });

	const cerrarSesion = useCallback(async () => {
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
				const usuario = await services.auth.obtenerPerfil();
				if (!cancelled) setState({ status: 'signedIn', usuario });
			} catch {
				if (!cancelled) await cerrarSesion();
			}
		})();
		return () => {
			cancelled = true;
		};
	}, [cerrarSesion]);

	// A 401 on an authenticated request means the token expired or was revoked.
	useEffect(() => onSessionExpired(() => void cerrarSesion()), [cerrarSesion]);

	const iniciarSesion = useCallback(async (credenciales: Credenciales) => {
		const sesion = await services.auth.iniciarSesion(credenciales);
		await services.tokenStore.set(sesion.token);
		setState({ status: 'signedIn', usuario: sesion.usuario });
	}, []);

	const registrar = useCallback(
		async (registro: RegistroUsuario) => {
			await services.auth.registrar(registro);
			await iniciarSesion({ identificador: registro.userName, contrasenia: registro.contrasenia });
		},
		[iniciarSesion],
	);

	const value = useMemo(
		() => ({ state, iniciarSesion, registrar, cerrarSesion }),
		[state, iniciarSesion, registrar, cerrarSesion],
	);
	return <SessionContext.Provider value={value}>{children}</SessionContext.Provider>;
}

export function useSession(): SessionApi {
	const context = useContext(SessionContext);
	if (context === undefined) throw new Error('useSession must be used inside SessionProvider.');
	return context;
}
