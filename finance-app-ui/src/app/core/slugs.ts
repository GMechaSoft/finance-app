import { Cuenta } from './modelos';

/**
 * URL segment of each account, by account id. Ids must never be shown to the user and the address bar is
 * visible, so an account is addressed by its name. Accounts whose names collide get a numeric suffix in the
 * order of their ids, which are time-ordered: an account keeps its segment when newer ones are created.
 */
export function slugsDeCuentas(cuentas: readonly Cuenta[]): ReadonlyMap<string, string> {
    const usados = new Set<string>();
    const slugs = new Map<string, string>();
    for (const cuenta of [...cuentas].sort((a, b) => (a.id < b.id ? -1 : 1))) {
        const base = slug(cuenta.nombre);
        let candidato = base;
        for (let n = 2; usados.has(candidato); n++) candidato = `${base}-${n}`;
        usados.add(candidato);
        slugs.set(cuenta.id, candidato);
    }
    return slugs;
}

function slug(nombre: string): string {
    const limpio = nombre
        .normalize('NFD')
        .replace(/\p{Diacritic}/gu, '')
        .toLowerCase()
        .replace(/[^a-z0-9]+/g, '-')
        .replace(/^-+|-+$/g, '');
    return limpio === '' ? 'cuenta' : limpio;
}
