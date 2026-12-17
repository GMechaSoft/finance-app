import { Stack } from 'expo-router';

export default function AppLayout() {
	return (
		<Stack>
			<Stack.Screen name="index" options={{ title: 'Persons' }} />
			<Stack.Screen name="persona/[id]" options={{ title: 'Accounts' }} />
			<Stack.Screen name="persona/form" options={{ title: 'Person', presentation: 'modal' }} />
			<Stack.Screen name="cuenta/[id]" options={{ title: 'Account' }} />
			<Stack.Screen name="cuenta/form" options={{ title: 'Account', presentation: 'modal' }} />
			<Stack.Screen name="nota/form" options={{ title: 'Note', presentation: 'modal' }} />
			<Stack.Screen name="transferencia/form" options={{ title: 'Transfer', presentation: 'modal' }} />
		</Stack>
	);
}
