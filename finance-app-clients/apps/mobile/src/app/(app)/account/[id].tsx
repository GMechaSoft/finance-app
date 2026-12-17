import { Stack, useLocalSearchParams, useRouter } from 'expo-router';
import { Alert } from 'react-native';
import {
	useCategories,
	useConcepts,
	useAccount,
	useDeleteAccount,
	useFinancialInstitutions,
	useAccountNotes,
	useRecalculateBalance,
} from '../../../data/queries';
import { formatMoney, formatNote, errorMessage, ACCOUNT_TYPE_LABEL } from '../../../format/format';
import { Button, ErrorText, Muted, QueryState, Row, Screen, Title } from '../../../ui/components';

export default function AccountScreen() {
	const { id } = useLocalSearchParams<{ id: string }>();
	const router = useRouter();
	const account = useAccount(id);
	const institutions = useFinancialInstitutions();
	const categories = useCategories();
	const concepts = useConcepts();
	const notes = useAccountNotes(id);
	const recalculate = useRecalculateBalance();
	const remove = useDeleteAccount();

	const confirmDelete = () =>
		Alert.alert('Delete account', 'This cannot be undone.', [
			{ text: 'Cancel', style: 'cancel' },
			{
				text: 'Delete',
				style: 'destructive',
				onPress: () => remove.mutate(id, { onSuccess: () => router.back() }),
			},
		]);

	const actionError = recalculate.error ?? remove.error;
	const currency = account.data?.currency;
	const institution = institutions.data?.find((e) => e.id === account.data?.financialInstitutionId);

	return (
		<Screen>
			<Stack.Screen options={{ title: account.data?.name ?? 'Account' }} />
			<QueryState loading={account.isPending} error={account.error ? errorMessage(account.error) : undefined}>
				{account.data === undefined ? null : (
					<>
						<Title>{formatMoney(account.data.balance, account.data.currency)}</Title>
						<Muted>
							{institution === undefined ? null : `${institution.name} · `}
							{ACCOUNT_TYPE_LABEL[account.data.type]} · opening{' '}
							{formatMoney(account.data.initialBalance, account.data.currency)}
						</Muted>
					</>
				)}
			</QueryState>

			<Title>Notes</Title>
			<QueryState loading={notes.isPending} error={notes.error ? errorMessage(notes.error) : undefined}>
				{notes.data?.length === 0 ? <Muted>No notes yet.</Muted> : null}
				{currency === undefined
					? null
					: notes.data?.map((note) => (
							<Row
								key={note.id}
								title={formatNote(note, currency)}
								subtitle={[
									note.date,
									note.transferId === null ? null : 'Transfer',
									note.instalmentCount === null ? null : `${note.instalmentCount} instalments`,
									categories.data?.find((c) => c.id === note.categoryId)?.name,
									concepts.data?.find((c) => c.id === note.conceptId)?.name,
									note.comment,
								]
									.filter((p) => p !== undefined && p !== null && p !== '')
									.join(' · ')}
								onPress={() =>
									router.push({ pathname: '/note/form', params: { id: note.id, accountId: id } })
								}
							/>
						))}
			</QueryState>

			<Button
				label="Add note"
				onPress={() => router.push({ pathname: '/note/form', params: { accountId: id } })}
			/>
			<Button
				label="Transfer"
				variant="secondary"
				onPress={() => router.push({ pathname: '/transfer/form', params: { accountId: id } })}
			/>
			<Button
				label={recalculate.isPending ? 'Recalculating…' : 'Recalculate balance'}
				variant="secondary"
				onPress={() => recalculate.mutate(id)}
				disabled={recalculate.isPending}
			/>
			<Button
				label="Edit account"
				variant="secondary"
				onPress={() => router.push({ pathname: '/account/form', params: { id } })}
			/>
			<Button label="Delete account" variant="danger" onPress={confirmDelete} />
			<ErrorText message={actionError ? errorMessage(actionError) : undefined} />
		</Screen>
	);
}
