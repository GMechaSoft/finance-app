import { NoteType } from '@finance/core';
import { useLocalSearchParams, useRouter } from 'expo-router';
import { useEffect, useState } from 'react';
import { Alert } from 'react-native';
import { useCategories, useConcepts, useDeleteNote, useSaveNote, useNote } from '../../../data/queries';
import { isIsoDate, todayIso, errorMessage, parseAmount, optionalText, NOTE_TYPE_LABEL } from '../../../format/format';
import { Button, Choice, ErrorText, Field, Muted, QueryState, Screen } from '../../../ui/components';

const TYPES = Object.values(NoteType).map((value) => ({ value, label: NOTE_TYPE_LABEL[value] }));

/** The API takes `null` for "not classified"; the chips need a value of their own. */
const NONE = '';

export default function NoteFormScreen() {
	const { id, accountId } = useLocalSearchParams<{ id?: string; accountId?: string }>();
	const router = useRouter();
	const existing = useNote(id);
	const categories = useCategories();
	const concepts = useConcepts();
	const save = useSaveNote();
	const remove = useDeleteNote();
	const [type, setType] = useState<NoteType>(NoteType.Credit);
	const [amount, setAmount] = useState('');
	const [date, setDate] = useState(todayIso());
	const [comment, setComment] = useState('');
	const [categoryId, setCategoryId] = useState(NONE);
	const [conceptId, setConceptId] = useState(NONE);
	const [error, setError] = useState<string>();

	useEffect(() => {
		const note = existing.data;
		if (note === undefined) return;
		setType(note.type);
		setAmount(String(note.amount));
		setDate(note.date);
		setComment(note.comment ?? '');
		setCategoryId(note.categoryId ?? NONE);
		setConceptId(note.conceptId ?? NONE);
	}, [existing.data]);

	// Inactive ones are offered only to the note that already has them.
	const categoryOptions = [
		{ value: NONE, label: 'None' },
		...(categories.data ?? [])
			.filter((c) => c.isActive || c.id === existing.data?.categoryId)
			.map((c) => ({ value: c.id, label: c.name })),
	];
	const conceptOptions = [
		{ value: NONE, label: 'None' },
		...(concepts.data ?? [])
			.filter((c) => c.categoryId === categoryId && (c.isActive || c.id === existing.data?.conceptId))
			.map((c) => ({ value: c.id, label: c.name })),
	];

	const chooseCategory = (value: string) => {
		setCategoryId(value);
		// A concept belongs to one category.
		if (value !== categoryId) setConceptId(NONE);
	};

	const submit = () => {
		const account = existing.data?.accountId ?? accountId;
		const numericAmount = parseAmount(amount);
		if (account === undefined) return setError('The note has no account.');
		if (numericAmount === undefined) return setError('Amount must be a number.');
		if (!isIsoDate(date)) return setError('Date must be YYYY-MM-DD.');
		setError(undefined);
		save.mutate(
			{
				id,
				note: {
					accountId: account,
					type,
					amount: numericAmount,
					date,
					comment: optionalText(comment),
					categoryId: optionalText(categoryId),
					conceptId: optionalText(conceptId),
				},
			},
			{ onSuccess: () => router.back(), onError: (e) => setError(errorMessage(e)) },
		);
	};

	const isTransfer = existing.data !== undefined && existing.data.transferId !== null;
	const isPurchase = existing.data !== undefined && existing.data.instalmentCount !== null;
	const deleteNotice = isTransfer
		? 'The transfer is deleted in both accounts and their balances are adjusted.'
		: 'The account balance is adjusted.';

	const confirmDelete = () =>
		Alert.alert('Delete note', deleteNotice, [
			{ text: 'Cancel', style: 'cancel' },
			{
				text: 'Delete',
				style: 'destructive',
				onPress: () =>
					id !== undefined &&
					remove.mutate(id, {
						onSuccess: () => router.back(),
						onError: (e) => setError(errorMessage(e)),
					}),
			},
		]);

	return (
		<Screen>
			<QueryState
				loading={id !== undefined && existing.isPending}
				error={existing.error ? errorMessage(existing.error) : undefined}
			>
				{isTransfer ? (
					<Muted>Part of a transfer: amount, date and comment also change in the other account.</Muted>
				) : isPurchase ? (
					<Muted>Card purchase: its instalments are edited on the web.</Muted>
				) : (
					<Choice label="Type" options={TYPES} value={type} onChange={setType} />
				)}
				<Field label="Amount" value={amount} onChangeText={setAmount} keyboardType="decimal-pad" />
				<Field label="Date (YYYY-MM-DD)" value={date} onChangeText={setDate} />
				<Choice label="Category" options={categoryOptions} value={categoryId} onChange={chooseCategory} />
				{conceptOptions.length > 1 ? (
					<Choice label="Concept" options={conceptOptions} value={conceptId} onChange={setConceptId} />
				) : null}
				<Field label="Comment" value={comment} onChangeText={setComment} multiline />
				<ErrorText message={error} />
				<Button label={save.isPending ? 'Saving…' : 'Save'} onPress={submit} disabled={save.isPending} />
				{id === undefined ? null : <Button label="Delete note" variant="danger" onPress={confirmDelete} />}
			</QueryState>
		</Screen>
	);
}
