import { Stack } from 'expo-router';

export default function AppLayout() {
	return (
		<Stack>
			<Stack.Screen name="index" options={{ title: 'Persons' }} />
			<Stack.Screen name="person/[id]" options={{ title: 'Accounts' }} />
			<Stack.Screen name="person/form" options={{ title: 'Person', presentation: 'modal' }} />
			<Stack.Screen name="account/[id]" options={{ title: 'Account' }} />
			<Stack.Screen name="account/form" options={{ title: 'Account', presentation: 'modal' }} />
			<Stack.Screen name="note/form" options={{ title: 'Note', presentation: 'modal' }} />
			<Stack.Screen name="transfer/form" options={{ title: 'Transfer', presentation: 'modal' }} />
		</Stack>
	);
}
