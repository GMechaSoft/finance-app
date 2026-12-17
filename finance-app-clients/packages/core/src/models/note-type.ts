/** Note type. Numeric values match the API's `NoteType` enum, which is serialized as a number. */
export const NoteType = {
	Debit: 1,
	Credit: 2,
} as const;

export type NoteType = (typeof NoteType)[keyof typeof NoteType];
