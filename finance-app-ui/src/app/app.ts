import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { Sesion } from './core/sesion';

@Component({
    selector: 'app-root',
    imports: [RouterLink, RouterLinkActive, RouterOutlet],
    templateUrl: './app.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class App {
    private readonly sesion = inject(Sesion);
    private readonly router = inject(Router);

    protected readonly usuario = this.sesion.usuario;

    protected salir(): void {
        this.sesion.cerrar();
        void this.router.navigateByUrl('/login');
    }
}
