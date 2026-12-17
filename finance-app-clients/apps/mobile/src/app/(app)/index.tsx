import { useRouter } from 'expo-router';
import { errorMessage, fullName } from '../../format/format';
import { usePersons } from '../../data/queries';
import { useSession } from '../../session/session-provider';
import { Button, Muted, QueryState, Row, Screen, Title } from '../../ui/components';

export default function PersonsScreen() {
	const router = useRouter();
	const { state, signOut } = useSession();
	const persons = usePersons();

	return (
		<Screen>
			<Title>{state.status === 'signedIn' ? `Hello, ${state.user.name}` : 'Persons'}</Title>
			<QueryState loading={persons.isPending} error={persons.error ? errorMessage(persons.error) : undefined}>
				{persons.data?.length === 0 ? <Muted>No persons yet. Add the first one.</Muted> : null}
				{persons.data?.map((person) => (
					<Row key={person.id} title={fullName(person)} onPress={() => router.push(`/person/${person.id}`)} />
				))}
			</QueryState>
			<Button label="Add person" onPress={() => router.push('/person/form')} />
			<Button label="Sign out" variant="secondary" onPress={() => void signOut()} />
		</Screen>
	);
}
