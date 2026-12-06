import { DomainError } from '@finance/core';

/** The session is missing, expired or the credentials are wrong (HTTP 401). */
export class UnauthorizedError extends DomainError {}

/** The server could not be reached, or answered with something that is not a client error mapped here. */
export class NetworkError extends DomainError {
	override readonly cause: unknown;

	constructor(message: string, cause?: unknown) {
		super(message);
		this.cause = cause;
	}
}
