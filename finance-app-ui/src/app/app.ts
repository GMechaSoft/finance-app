import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { Session } from './core/session';
import { Auth } from './services/auth';

@Component({
    selector: 'app-root',
    imports: [RouterLink, RouterLinkActive, RouterOutlet],
    templateUrl: './app.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class App {
    private readonly session = inject(Session);
    private readonly router = inject(Router);
    private readonly auth = inject(Auth);

    protected readonly user = this.session.user;

    protected signOut(): void {
        this.auth.logout().subscribe({
            next: () => void this.router.navigateByUrl('/login'),
            // Leaving now would sign in again with the cookie that is still there.
            error: () => alert('No se pudo cerrar la sesión. Inténtalo de nuevo.'),
        });
    }
}
