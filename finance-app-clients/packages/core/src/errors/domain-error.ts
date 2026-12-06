/** Base of the errors the finance backend reports. Mirrors the API's status mapping. */
export abstract class DomainError extends Error {
	override get name(): string {
		return this.constructor.name;
	}
}

/** The request broke a rule (HTTP 400). `validations` lists the individual messages, if any. */
export class ValidationError extends DomainError {
	readonly validations: readonly string[];

	constructor(message: string, validations: readonly string[] = []) {
		super(message);
		this.validations = validations;
	}
}

/** The record does not exist or belongs to another user (HTTP 404). */
export class NotFoundError extends DomainError {}

/** The operation conflicts with existing data, e.g. deleting an account that has notes (HTTP 409). */
export class ConflictError extends DomainError {}
