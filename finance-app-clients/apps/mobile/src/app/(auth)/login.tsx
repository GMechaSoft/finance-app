import { useRouter } from 'expo-router';
import { useState } from 'react';
import { mensajeDeError } from '../../format/format';
import { useSession } from '../../session/session-provider';
import { Button, ErrorText, Field, Muted, Screen, Title } from '../../ui/components';

export default function LoginScreen() {
	const router = useRouter();
	const { iniciarSesion } = useSession();
	const [identificador, setIdentificador] = useState('');
	const [contrasenia, setContrasenia] = useState('');
	const [error, setError] = useState<string>();
	const [busy, setBusy] = useState(false);

	const submit = async () => {
		if (identificador.trim() === '' || contrasenia === '')
			return setError('User name or email and password are required.');
		setBusy(true);
		setError(undefined);
		try {
			await iniciarSesion({ identificador: identificador.trim(), contrasenia });
		} catch (e) {
			setError(mensajeDeError(e));
			setBusy(false);
		}
	};

	return (
		<Screen>
			<Title>Finance App</Title>
			<Muted>Sign in to see your persons, accounts and notes.</Muted>
			<Field
				label="User name or email"
				value={identificador}
				onChangeText={setIdentificador}
				autoComplete="username"
			/>
			<Field
				label="Password"
				value={contrasenia}
				onChangeText={setContrasenia}
				secureTextEntry
				autoComplete="current-password"
			/>
			<ErrorText message={error} />
			<Button label={busy ? 'Signing in…' : 'Sign in'} onPress={submit} disabled={busy} />
			<Button label="Create account" variant="secondary" onPress={() => router.push('/register')} />
		</Screen>
	);
}
