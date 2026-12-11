import { useLocalSearchParams, useRouter } from 'expo-router';
import { useEffect, useState } from 'react';
import { useGuardarPersona, usePersona } from '../../../data/queries';
import { mensajeDeError, textoOpcional } from '../../../format/format';
import { Button, ErrorText, Field, QueryState, Screen } from '../../../ui/components';

export default function PersonaFormScreen() {
	const { id } = useLocalSearchParams<{ id?: string }>();
	const router = useRouter();
	const existing = usePersona(id);
	const guardar = useGuardarPersona();
	const [nombre, setNombre] = useState('');
	const [segundoNombre, setSegundoNombre] = useState('');
	const [primerApellido, setPrimerApellido] = useState('');
	const [segundoApellido, setSegundoApellido] = useState('');
	const [error, setError] = useState<string>();

	useEffect(() => {
		if (existing.data === undefined) return;
		setNombre(existing.data.nombre);
		setSegundoNombre(existing.data.segundoNombre ?? '');
		setPrimerApellido(existing.data.primerApellido);
		setSegundoApellido(existing.data.segundoApellido ?? '');
	}, [existing.data]);

	const submit = () => {
		if (nombre.trim() === '' || primerApellido.trim() === '')
			return setError('First name and last name are required.');
		setError(undefined);
		guardar.mutate(
			{
				id,
				persona: {
					nombre,
					segundoNombre: textoOpcional(segundoNombre),
					primerApellido,
					segundoApellido: textoOpcional(segundoApellido),
				},
			},
			{ onSuccess: () => router.back(), onError: (e) => setError(mensajeDeError(e)) },
		);
	};

	return (
		<Screen>
			<QueryState
				loading={id !== undefined && existing.isPending}
				error={existing.error ? mensajeDeError(existing.error) : undefined}
			>
				<Field label="First name" value={nombre} onChangeText={setNombre} autoCapitalize="words" />
				<Field
					label="Middle name"
					value={segundoNombre}
					onChangeText={setSegundoNombre}
					autoCapitalize="words"
				/>
				<Field
					label="Last name"
					value={primerApellido}
					onChangeText={setPrimerApellido}
					autoCapitalize="words"
				/>
				<Field
					label="Second last name"
					value={segundoApellido}
					onChangeText={setSegundoApellido}
					autoCapitalize="words"
				/>
				<ErrorText message={error} />
				<Button label={guardar.isPending ? 'Saving…' : 'Save'} onPress={submit} disabled={guardar.isPending} />
			</QueryState>
		</Screen>
	);
}
