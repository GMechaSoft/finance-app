import { ChangeDetectionStrategy, Component, inject, input, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { fieldError, errorMessage } from '../../core/errors';
import { requiredText } from '../../core/validators';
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
    readonly returnUrl = input<string>();

    protected readonly form = inject(NonNullableFormBuilder).group({
        identifier: ['', requiredText],
        password: ['', requiredText],
        rememberMe: [false],
    });
    protected readonly error = signal<string | null>(null);
    protected readonly submitting = signal(false);
    protected readonly errorOf = fieldError;

    protected signIn(): void {
        this.form.markAllAsTouched();
        if (this.form.invalid || this.submitting()) return;

        this.submitting.set(true);
        this.error.set(null);
        this.auth.login(this.form.getRawValue()).subscribe({
            // navigateByUrl only accepts routes of this app, so "returnUrl" cannot lead to another site.
            next: () => void this.router.navigateByUrl(this.returnUrl() ?? '/cuentas'),
            error: (error: unknown) => {
                this.error.set(errorMessage(error));
                this.submitting.set(false);
            },
        });
    }
}
