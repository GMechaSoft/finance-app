import { Categoria, Concepto, Nota } from './modelos';

/** Categories that a movement can take: the active ones, plus the one it already has. */
export function categoriasElegibles(
    categorias: readonly Categoria[],
    actual: string | null,
): Categoria[] {
    return categorias.filter((c) => c.esActiva || c.id === actual);
}

/** Concepts of a category that a movement can take: the active ones, plus the one it already has. */
export function conceptosElegibles(
    conceptos: readonly Concepto[],
    categoriaId: string | null,
    actual: string | null,
): Concepto[] {
    return conceptos.filter(
        (c) => c.categoriaId === categoriaId && (c.esActivo || c.id === actual),
    );
}

/** "Servicios · Internet", "Servicios", or nothing for a movement that is not classified. */
export function describirClasificacion(
    nota: Pick<Nota, 'categoriaId' | 'conceptoId'>,
    categorias: readonly Categoria[],
    conceptos: readonly Concepto[],
): string {
    const categoria = categorias.find((c) => c.id === nota.categoriaId);
    const concepto = conceptos.find((c) => c.id === nota.conceptoId);
    return [categoria, concepto].flatMap((x) => x?.nombre ?? []).join(' · ');
}
