import { Currency, AccountType } from '@finance/core';
import { useLocalSearchParams, useRouter } from 'expo-router';
import { useEffect, useState } from 'react';
import { useAccount, useFinancialInstitutions, useSaveAccount } from '../../../data/queries';
import {
	isIsoDate,
	todayIso,
	CURRENCY_LABEL,
	errorMessage,
	optionalText,
	ACCOUNT_TYPE_LABEL,
} from '../../../format/format';
import { Button, Choice, ErrorText, Field, Muted, QueryState, Screen } from '../../../ui/components';

const TYPES = Object.values(AccountType).map((value) => ({ value, label: ACCOUNT_TYPE_LABEL[value] }));
const CURRENCIES = Object.values(Currency).map((value) => ({ value, label: CURRENCY_LABEL[value] }));

export default function AccountFormScreen() {
	const { id, personId } = useLocalSearchParams<{ id?: string; personId?: string }>();
	const router = useRouter();
	const existing = useAccount(id);
	const institutions = useFinancialInstitutions();
	const save = useSaveAccount();
	const [name, setName] = useState('');
	const [type, setType] = useState<AccountType>(AccountType.Debit);
	const [currency, setCurrency] = useState<Currency>(Currency.USD);
	const [financialInstitutionId, setFinancialInstitutionId] = useState<string>();
	const [cutoffDate, setCutoffDate] = useState(todayIso());
	const [remarks, setRemarks] = useState('');
	const [error, setError] = useState<string>();

	useEffect(() => {
		const account = existing.data;
		if (account === undefined) return;
		setName(account.name);
		setType(account.type);
		setCurrency(account.currency);
		setFinancialInstitutionId(account.financialInstitutionId);
		setCutoffDate(account.cutoffDate);
		setRemarks(account.remarks ?? '');
	}, [existing.data]);

	const submit = () => {
		const owner = existing.data?.personId ?? personId;
		if (owner === undefined) return setError('The account has no person.');
		if (name.trim() === '') return setError('Name is required.');
		if (financialInstitutionId === undefined) return setError('Choose the bank, wallet or cash.');
		if (!isIsoDate(cutoffDate)) return setError('Cut-off date must be YYYY-MM-DD.');
		setError(undefined);
		save.mutate(
			{
				id,
				account: {
					name,
					type,
					personId: owner,
					currency,
					financialInstitutionId,
					cutoffDate,
					remarks: optionalText(remarks),
				},
			},
			{ onSuccess: () => router.back(), onError: (e) => setError(errorMessage(e)) },
		);
	};

	const loadError = existing.error ?? institutions.error;

	return (
		<Screen>
			<QueryState
				loading={institutions.isPending || (id !== undefined && existing.isPending)}
				error={loadError ? errorMessage(loadError) : undefined}
			>
				<Field label="Name" value={name} onChangeText={setName} autoCapitalize="words" />
				<Choice label="Type" options={TYPES} value={type} onChange={setType} />
				<Choice label="Currency" options={CURRENCIES} value={currency} onChange={setCurrency} />
				<Choice
					label="Bank, wallet or cash"
					options={(institutions.data ?? []).map((e) => ({ value: e.id, label: e.name }))}
					value={financialInstitutionId}
					onChange={setFinancialInstitutionId}
				/>
				{id === undefined ? (
					<Muted>The account starts at 0. Record the money it already has, or what you already owe, as a note.</Muted>
				) : null}
				<Field label="Cut-off date (YYYY-MM-DD)" value={cutoffDate} onChangeText={setCutoffDate} />
				<Field label="Observation" value={remarks} onChangeText={setRemarks} multiline />
				<ErrorText message={error} />
				<Button label={save.isPending ? 'Saving…' : 'Save'} onPress={submit} disabled={save.isPending} />
			</QueryState>
		</Screen>
	);
}
