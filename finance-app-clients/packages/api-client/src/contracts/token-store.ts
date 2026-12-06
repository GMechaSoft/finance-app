/** Where the access token is kept. The app provides the adapter (e.g. `expo-secure-store`). */
export interface TokenStore {
	get(): Promise<string | null>;
	set(token: string): Promise<void>;
	clear(): Promise<void>;
}
