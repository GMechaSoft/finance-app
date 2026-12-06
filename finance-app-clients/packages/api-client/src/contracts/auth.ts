export interface PerfilUsuario {
	readonly id: string;
	readonly name: string;
	readonly userName: string;
	readonly email: string;
}

export interface Sesion {
	readonly token: string;
	/** UTC instant at which the token expires (ISO 8601). */
	readonly expiraEn: string;
	readonly usuario: PerfilUsuario;
}

export interface Credenciales {
	/** User name or email. */
	readonly identificador: string;
	readonly contrasenia: string;
}

export interface RegistroUsuario {
	readonly name: string;
	readonly userName: string;
	readonly email: string;
	readonly contrasenia: string;
	readonly confirmContrasenia: string;
}

export interface AuthGateway {
	iniciarSesion(credenciales: Credenciales, signal?: AbortSignal): Promise<Sesion>;
	registrar(registro: RegistroUsuario, signal?: AbortSignal): Promise<PerfilUsuario>;
	obtenerPerfil(signal?: AbortSignal): Promise<PerfilUsuario>;
}
