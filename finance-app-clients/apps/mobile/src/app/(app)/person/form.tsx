import { useLocalSearchParams, useRouter } from 'expo-router';
import { useEffect, useState } from 'react';
import { useSavePerson, usePerson } from '../../../data/queries';
import { errorMessage, optionalText } from '../../../format/format';
import { Button, ErrorText, Field, QueryState, Screen } from '../../../ui/components';

export default function PersonFormScreen() {
	const { id } = useLocalSearchParams<{ id?: string }>();
	const router = useRouter();
	const existing = usePerson(id);
	const save = useSavePerson();
	const [name, setName] = useState('');
	const [middleName, setMiddleName] = useState('');
	const [firstSurname, setFirstSurname] = useState('');
	const [secondSurname, setSecondSurname] = useState('');
	const [error, setError] = useState<string>();

	useEffect(() => {
		if (existing.data === undefined) return;
		setName(existing.data.name);
		setMiddleName(existing.data.middleName ?? '');
		setFirstSurname(existing.data.firstSurname);
		setSecondSurname(existing.data.secondSurname ?? '');
	}, [existing.data]);

	const submit = () => {
		if (name.trim() === '' || firstSurname.trim() === '') return setError('First name and last name are required.');
		setError(undefined);
		save.mutate(
			{
				id,
				person: {
					name,
					middleName: optionalText(middleName),
					firstSurname,
					secondSurname: optionalText(secondSurname),
				},
			},
			{ onSuccess: () => router.back(), onError: (e) => setError(errorMessage(e)) },
		);
	};

	return (
		<Screen>
			<QueryState
				loading={id !== undefined && existing.isPending}
				error={existing.error ? errorMessage(existing.error) : undefined}
			>
				<Field label="First name" value={name} onChangeText={setName} autoCapitalize="words" />
				<Field label="Middle name" value={middleName} onChangeText={setMiddleName} autoCapitalize="words" />
				<Field label="Last name" value={firstSurname} onChangeText={setFirstSurname} autoCapitalize="words" />
				<Field
					label="Second last name"
					value={secondSurname}
					onChangeText={setSecondSurname}
					autoCapitalize="words"
				/>
				<ErrorText message={error} />
				<Button label={save.isPending ? 'Saving…' : 'Save'} onPress={submit} disabled={save.isPending} />
			</QueryState>
		</Screen>
	);
}
