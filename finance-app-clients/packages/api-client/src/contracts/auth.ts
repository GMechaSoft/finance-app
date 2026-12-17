export interface UserProfile {
	readonly id: string;
	readonly name: string;
	readonly userName: string;
	readonly email: string;
}

export interface Session {
	readonly token: string;
	/** UTC instant at which the token expires (ISO 8601). */
	readonly expiresAt: string;
	readonly user: UserProfile;
}

export interface Credentials {
	/** User name or email. */
	readonly identifier: string;
	readonly password: string;
}

export interface UserRegistration {
	readonly name: string;
	readonly userName: string;
	readonly email: string;
	readonly password: string;
	readonly confirmPassword: string;
}

export interface AuthGateway {
	signIn(credentials: Credentials, signal?: AbortSignal): Promise<Session>;
	register(registration: UserRegistration, signal?: AbortSignal): Promise<UserProfile>;
	getProfile(signal?: AbortSignal): Promise<UserProfile>;
}
