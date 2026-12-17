import { Account } from './models';

/**
 * URL segment of each account, by account id. Ids must never be shown to the user and the address bar is
 * visible, so an account is addressed by its name. Accounts whose names collide get a numeric suffix in the
 * order of their ids, which are time-ordered: an account keeps its segment when newer ones are created.
 */
export function accountSlugs(accounts: readonly Account[]): ReadonlyMap<string, string> {
    const used = new Set<string>();
    const slugs = new Map<string, string>();
    for (const account of [...accounts].sort((a, b) => (a.id < b.id ? -1 : 1))) {
        const base = slug(account.name);
        let candidate = base;
        for (let n = 2; used.has(candidate); n++) candidate = `${base}-${n}`;
        used.add(candidate);
        slugs.set(account.id, candidate);
    }
    return slugs;
}

function slug(name: string): string {
    const clean = name
        .normalize('NFD')
        .replace(/\p{Diacritic}/gu, '')
        .toLowerCase()
        .replace(/[^a-z0-9]+/g, '-')
        .replace(/^-+|-+$/g, '');
    return clean === '' ? 'cuenta' : clean;
}
