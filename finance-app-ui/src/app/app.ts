import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { Session } from './core/session';

@Component({
    selector: 'app-root',
    imports: [RouterLink, RouterLinkActive, RouterOutlet],
    templateUrl: './app.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class App {
    private readonly session = inject(Session);
    private readonly router = inject(Router);

    protected readonly user = this.session.user;

    protected signOut(): void {
        this.session.close();
        void this.router.navigateByUrl('/login');
    }
}
