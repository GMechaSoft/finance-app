import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { Stack } from 'expo-router';
import { StatusBar } from 'expo-status-bar';
import { ActivityIndicator, View } from 'react-native';
import { SessionProvider, useSession } from '../session/session-provider';

const queryClient = new QueryClient({
	defaultOptions: { queries: { retry: 1, staleTime: 15_000 } },
});

function RootNavigator() {
	const { state } = useSession();

	if (state.status === 'loading') {
		return (
			<View style={{ flex: 1, justifyContent: 'center' }}>
				<ActivityIndicator />
			</View>
		);
	}

	const signedIn = state.status === 'signedIn';
	return (
		<Stack screenOptions={{ headerShown: false }}>
			<Stack.Protected guard={signedIn}>
				<Stack.Screen name="(app)" />
			</Stack.Protected>
			<Stack.Protected guard={!signedIn}>
				<Stack.Screen name="(auth)" />
			</Stack.Protected>
		</Stack>
	);
}

export default function RootLayout() {
	return (
		<QueryClientProvider client={queryClient}>
			<SessionProvider>
				<StatusBar style="auto" />
				<RootNavigator />
			</SessionProvider>
		</QueryClientProvider>
	);
}
