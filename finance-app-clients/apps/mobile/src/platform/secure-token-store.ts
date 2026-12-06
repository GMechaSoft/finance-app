import type { TokenStore } from '@finance/api-client';
import * as SecureStore from 'expo-secure-store';

const KEY = 'finance.accessToken';

/** Keeps the access token in the OS keystore (Android Keystore / iOS Keychain). */
export const secureTokenStore: TokenStore = {
	get: () => SecureStore.getItemAsync(KEY),
	set: (token) => SecureStore.setItemAsync(KEY, token),
	clear: () => SecureStore.deleteItemAsync(KEY),
};
