export interface Person {
	readonly id: string;
	readonly name: string;
	/** `null` when the person has no middle name. */
	readonly middleName: string | null;
	readonly firstSurname: string;
	/** `null` when the person has no second surname. */
	readonly secondSurname: string | null;
}
