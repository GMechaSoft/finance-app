import { Injectable, computed, signal } from '@angular/core';
import { SessionDto } from './models';

const KEY = 'finance.session';

/**
 * Signed-in session. It lives in `sessionStorage`: it survives a reload and ends with the tab, which limits how
 * long the token is exposed. When it expires, or the browser is opened again, a new one comes from the kept
 * session if the user asked for it (a cookie that scripts cannot read, ADR-0024).
 */
@Injectable({ providedIn: 'root' })
export class Session {
    private readonly current = signal<SessionDto | null>(read());

    readonly user = computed(() => this.current()?.user ?? null);

    /** Token to send; `null` without a session or once it has expired. */
    token(): string | null {
        const session = this.current();
        return session !== null && Date.parse(session.expiresAt) > Date.now()
            ? session.token
            : null;
    }

    start(session: SessionDto): void {
        sessionStorage.setItem(KEY, JSON.stringify(session));
        this.current.set(session);
    }

    close(): void {
        sessionStorage.removeItem(KEY);
        this.current.set(null);
    }
}

function read(): SessionDto | null {
    try {
        const saved = JSON.parse(sessionStorage.getItem(KEY) ?? 'null') as SessionDto | null;
        return typeof saved?.token === 'string' ? saved : null;
    } catch {
        return null;
    }
}
