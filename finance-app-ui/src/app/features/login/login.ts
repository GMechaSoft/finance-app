import { ChangeDetectionStrategy, Component, inject, input, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { errorDeCampo, mensajeDeError } from '../../core/errores';
import { textoObligatorio } from '../../core/validadores';
import { Auth } from '../../services/auth';

@Component({
    selector: 'app-login',
    imports: [ReactiveFormsModule, RouterLink],
    templateUrl: './login.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Login {
    private readonly auth = inject(Auth);
    private readonly router = inject(Router);

    /** Page to return to after signing in (query parameter set by the guard). */
    readonly volver = input<string>();

    protected readonly form = inject(NonNullableFormBuilder).group({
        identificador: ['', textoObligatorio],
        contrasenia: ['', textoObligatorio],
    });
    protected readonly error = signal<string | null>(null);
    protected readonly enviando = signal(false);
    protected readonly errorDe = errorDeCampo;

    protected entrar(): void {
        this.form.markAllAsTouched();
        if (this.form.invalid || this.enviando()) return;

        this.enviando.set(true);
        this.error.set(null);
        this.auth.login(this.form.getRawValue()).subscribe({
            // navigateByUrl only accepts routes of this app, so "volver" cannot lead to another site.
            next: () => void this.router.navigateByUrl(this.volver() ?? '/cuentas'),
            error: (error: unknown) => {
                this.error.set(mensajeDeError(error));
                this.enviando.set(false);
            },
        });
    }
}
