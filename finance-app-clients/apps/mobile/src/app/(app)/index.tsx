import { useRouter } from 'expo-router';
import { mensajeDeError, nombreCompleto } from '../../format/format';
import { usePersonas } from '../../data/queries';
import { useSession } from '../../session/session-provider';
import { Button, Muted, QueryState, Row, Screen, Title } from '../../ui/components';

export default function PersonasScreen() {
	const router = useRouter();
	const { state, cerrarSesion } = useSession();
	const personas = usePersonas();

	return (
		<Screen>
			<Title>{state.status === 'signedIn' ? `Hello, ${state.usuario.name}` : 'Persons'}</Title>
			<QueryState
				loading={personas.isPending}
				error={personas.error ? mensajeDeError(personas.error) : undefined}
			>
				{personas.data?.length === 0 ? <Muted>No persons yet. Add the first one.</Muted> : null}
				{personas.data?.map((persona) => (
					<Row
						key={persona.id}
						title={nombreCompleto(persona)}
						onPress={() => router.push(`/persona/${persona.id}`)}
					/>
				))}
			</QueryState>
			<Button label="Add person" onPress={() => router.push('/persona/form')} />
			<Button label="Sign out" variant="secondary" onPress={() => void cerrarSesion()} />
		</Screen>
	);
}
