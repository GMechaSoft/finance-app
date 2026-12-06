import { useState } from 'react';
import { mensajeDeError } from '../../format/format';
import { useSession } from '../../session/session-provider';
import { Button, ErrorText, Field, Screen } from '../../ui/components';

export default function RegisterScreen() {
	const { registrar } = useSession();
	const [name, setName] = useState('');
	const [userName, setUserName] = useState('');
	const [email, setEmail] = useState('');
	const [contrasenia, setContrasenia] = useState('');
	const [confirmContrasenia, setConfirmContrasenia] = useState('');
	const [error, setError] = useState<string>();
	const [busy, setBusy] = useState(false);

	const submit = async () => {
		if ([name, userName, email, contrasenia].some((v) => v.trim() === ''))
			return setError('Every field is required.');
		setBusy(true);
		setError(undefined);
		try {
			await registrar({
				name: name.trim(),
				userName: userName.trim(),
				email: email.trim(),
				contrasenia,
				confirmContrasenia,
			});
		} catch (e) {
			setError(mensajeDeError(e));
			setBusy(false);
		}
	};

	return (
		<Screen>
			<Field label="Name" value={name} onChangeText={setName} autoCapitalize="words" />
			<Field label="User name" value={userName} onChangeText={setUserName} autoComplete="username-new" />
			<Field
				label="Email"
				value={email}
				onChangeText={setEmail}
				keyboardType="email-address"
				autoComplete="email"
			/>
			<Field
				label="Password"
				value={contrasenia}
				onChangeText={setContrasenia}
				secureTextEntry
				autoComplete="password-new"
			/>
			<Field
				label="Confirm password"
				value={confirmContrasenia}
				onChangeText={setConfirmContrasenia}
				secureTextEntry
			/>
			<ErrorText message={error} />
			<Button label={busy ? 'Creating…' : 'Create account'} onPress={submit} disabled={busy} />
		</Screen>
	);
}
