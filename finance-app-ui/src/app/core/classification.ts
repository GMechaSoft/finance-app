import { Category, Concept, Note } from './models';

/** Categories that a movement can take: the active ones, plus the one it already has. */
export function eligibleCategories(
    categories: readonly Category[],
    current: string | null,
): Category[] {
    return categories.filter((c) => c.isActive || c.id === current);
}

/** Concepts of a category that a movement can take: the active ones, plus the one it already has. */
export function eligibleConcepts(
    concepts: readonly Concept[],
    categoryId: string | null,
    current: string | null,
): Concept[] {
    return concepts.filter((c) => c.categoryId === categoryId && (c.isActive || c.id === current));
}

/** "Servicios · Internet", "Servicios", or nothing for a movement that is not classified. */
export function describeClassification(
    note: Pick<Note, 'categoryId' | 'conceptId'>,
    categories: readonly Category[],
    concepts: readonly Concept[],
): string {
    const category = categories.find((c) => c.id === note.categoryId);
    const concept = concepts.find((c) => c.id === note.conceptId);
    return [category, concept].flatMap((x) => x?.name ?? []).join(' · ');
}
