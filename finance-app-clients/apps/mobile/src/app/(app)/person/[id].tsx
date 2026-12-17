import { Stack, useLocalSearchParams, useRouter } from 'expo-router';
import { Alert } from 'react-native';
import { usePersonAccounts, useDeletePerson, usePerson } from '../../../data/queries';
import { accountLabel, formatMoney, errorMessage, fullName } from '../../../format/format';
import { Button, ErrorText, Muted, QueryState, Row, Screen, Title } from '../../../ui/components';

export default function PersonScreen() {
	const { id } = useLocalSearchParams<{ id: string }>();
	const router = useRouter();
	const person = usePerson(id);
	const accounts = usePersonAccounts(id);
	const remove = useDeletePerson();

	const confirmDelete = () =>
		Alert.alert('Delete person', 'This cannot be undone.', [
			{ text: 'Cancel', style: 'cancel' },
			{
				text: 'Delete',
				style: 'destructive',
				onPress: () => remove.mutate(id, { onSuccess: () => router.back() }),
			},
		]);

	return (
		<Screen>
			<Stack.Screen options={{ title: person.data === undefined ? 'Accounts' : fullName(person.data) }} />
			<Title>Accounts</Title>
			<QueryState loading={accounts.isPending} error={accounts.error ? errorMessage(accounts.error) : undefined}>
				{accounts.data?.length === 0 ? <Muted>No accounts yet.</Muted> : null}
				{accounts.data?.map((account) => (
					<Row
						key={account.id}
						title={accountLabel(account)}
						trailing={formatMoney(account.balance, account.currency)}
						onPress={() => router.push(`/account/${account.id}`)}
					/>
				))}
			</QueryState>
			<Button
				label="Add account"
				onPress={() => router.push({ pathname: '/account/form', params: { personId: id } })}
			/>
			<Button
				label="Edit person"
				variant="secondary"
				onPress={() => router.push({ pathname: '/person/form', params: { id } })}
			/>
			<Button label="Delete person" variant="danger" onPress={confirmDelete} />
			<ErrorText message={remove.error ? errorMessage(remove.error) : undefined} />
		</Screen>
	);
}
