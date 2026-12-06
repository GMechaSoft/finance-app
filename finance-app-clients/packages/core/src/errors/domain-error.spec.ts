import { describe, expect, it } from 'vitest';
import { ConflictError, DomainError, NotFoundError, ValidationError } from './domain-error';

describe('DomainError', () => {
	it('ValidationError_WhenCreatedWithoutValidations_ShouldHaveEmptyList', () => {
		const error = new ValidationError('Invalid');

		expect(error.validations).toEqual([]);
		expect(error.message).toBe('Invalid');
	});

	it('ValidationError_WhenCreatedWithValidations_ShouldKeepThem', () => {
		const error = new ValidationError('Invalid', ['Name is required']);

		expect(error.validations).toEqual(['Name is required']);
	});

	it.each([
		['ValidationError', new ValidationError('x')],
		['NotFoundError', new NotFoundError('x')],
		['ConflictError', new ConflictError('x')],
	])('%s_WhenInspected_ShouldBeADomainErrorWithItsOwnName', (name, error) => {
		expect(error).toBeInstanceOf(DomainError);
		expect(error).toBeInstanceOf(Error);
		expect(error.name).toBe(name);
	});
});
