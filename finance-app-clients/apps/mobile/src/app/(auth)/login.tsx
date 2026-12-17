import { useRouter } from 'expo-router';
import { useState } from 'react';
import { errorMessage } from '../../format/format';
import { useSession } from '../../session/session-provider';
import { Button, ErrorText, Field, Muted, Screen, Title } from '../../ui/components';

export default function LoginScreen() {
	const router = useRouter();
	const { signIn } = useSession();
	const [identifier, setIdentifier] = useState('');
	const [password, setPassword] = useState('');
	const [error, setError] = useState<string>();
	const [busy, setBusy] = useState(false);

	const submit = async () => {
		if (identifier.trim() === '' || password === '')
			return setError('User name or email and password are required.');
		setBusy(true);
		setError(undefined);
		try {
			await signIn({ identifier: identifier.trim(), password });
		} catch (e) {
			setError(errorMessage(e));
			setBusy(false);
		}
	};

	return (
		<Screen>
			<Title>Finance App</Title>
			<Muted>Sign in to see your persons, accounts and notes.</Muted>
			<Field label="User name or email" value={identifier} onChangeText={setIdentifier} autoComplete="username" />
			<Field
				label="Password"
				value={password}
				onChangeText={setPassword}
				secureTextEntry
				autoComplete="current-password"
			/>
			<ErrorText message={error} />
			<Button label={busy ? 'Signing in…' : 'Sign in'} onPress={submit} disabled={busy} />
			<Button label="Create account" variant="secondary" onPress={() => router.push('/register')} />
		</Screen>
	);
}
