import { useLocalSearchParams, useRouter } from 'expo-router';
import { useState } from 'react';
import { useAccount, useAccounts, useTransfer } from '../../../data/queries';
import {
	isIsoDate,
	todayIso,
	errorMessage,
	parseAmount,
	optionalText,
	ACCOUNT_TYPE_LABEL,
} from '../../../format/format';
import { Button, Choice, ErrorText, Field, Muted, QueryState, Screen } from '../../../ui/components';

/** Moves money from the account to another one; towards a card or a loan it is a payment. */
export default function TransferFormScreen() {
	const { accountId } = useLocalSearchParams<{ accountId: string }>();
	const router = useRouter();
	const source = useAccount(accountId);
	const accounts = useAccounts();
	const transfer = useTransfer();
	const [destinationId, setDestinationId] = useState<string>();
	const [amount, setAmount] = useState('');
	const [date, setDate] = useState(todayIso());
	const [comment, setComment] = useState('');
	const [error, setError] = useState<string>();

	const destinations = (accounts.data ?? [])
		.filter((c) => c.id !== accountId && c.currency === source.data?.currency)
		.map((c) => ({ value: c.id, label: `${c.name} · ${ACCOUNT_TYPE_LABEL[c.type]}` }));

	const submit = () => {
		const numericAmount = parseAmount(amount);
		if (destinationId === undefined) return setError('Choose the destination account.');
		if (numericAmount === undefined) return setError('Amount must be a number.');
		if (!isIsoDate(date)) return setError('Date must be YYYY-MM-DD.');
		setError(undefined);
		transfer.mutate(
			{
				sourceAccountId: accountId,
				destinationAccountId: destinationId,
				amount: numericAmount,
				date,
				comment: optionalText(comment),
			},
			{ onSuccess: () => router.back(), onError: (e) => setError(errorMessage(e)) },
		);
	};

	const loadError = source.error ?? accounts.error;
	return (
		<Screen>
			<QueryState
				loading={source.isPending || accounts.isPending}
				error={loadError ? errorMessage(loadError) : undefined}
			>
				{destinations.length === 0 ? (
					<Muted>There is no other account in the same currency.</Muted>
				) : (
					<>
						<Choice label="To" options={destinations} value={destinationId} onChange={setDestinationId} />
						<Field label="Amount" value={amount} onChangeText={setAmount} keyboardType="decimal-pad" />
						<Field label="Date (YYYY-MM-DD)" value={date} onChangeText={setDate} />
						<Field label="Comment" value={comment} onChangeText={setComment} multiline />
						<ErrorText message={error} />
						<Button
							label={transfer.isPending ? 'Transferring…' : 'Transfer'}
							onPress={submit}
							disabled={transfer.isPending}
						/>
					</>
				)}
			</QueryState>
		</Screen>
	);
}
