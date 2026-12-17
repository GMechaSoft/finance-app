import { useState } from 'react';
import { errorMessage } from '../../format/format';
import { useSession } from '../../session/session-provider';
import { Button, ErrorText, Field, Screen } from '../../ui/components';

export default function RegisterScreen() {
	const { register } = useSession();
	const [name, setName] = useState('');
	const [userName, setUserName] = useState('');
	const [email, setEmail] = useState('');
	const [password, setPassword] = useState('');
	const [confirmPassword, setConfirmPassword] = useState('');
	const [error, setError] = useState<string>();
	const [busy, setBusy] = useState(false);

	const submit = async () => {
		if ([name, userName, email, password].some((v) => v.trim() === '')) return setError('Every field is required.');
		setBusy(true);
		setError(undefined);
		try {
			await register({
				name: name.trim(),
				userName: userName.trim(),
				email: email.trim(),
				password,
				confirmPassword,
			});
		} catch (e) {
			setError(errorMessage(e));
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
				value={password}
				onChangeText={setPassword}
				secureTextEntry
				autoComplete="password-new"
			/>
			<Field label="Confirm password" value={confirmPassword} onChangeText={setConfirmPassword} secureTextEntry />
			<ErrorText message={error} />
			<Button label={busy ? 'Creating…' : 'Create account'} onPress={submit} disabled={busy} />
		</Screen>
	);
}
