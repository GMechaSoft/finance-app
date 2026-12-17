import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import {
    FormBuilder,
    ReactiveFormsModule,
    Validators,
    type AbstractControl,
    type ValidationErrors,
    type FormGroup,
} from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Auth } from '../../services/auth';
import { Router, RouterLink } from '@angular/router';
import { errorMessage } from '../../core/errors';

@Component({
    selector: 'app-register',
    imports: [CommonModule, ReactiveFormsModule, RouterLink],
    templateUrl: './register.html',
    styles: ``,
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Register {
    private readonly fb = inject(FormBuilder);
    private readonly authService = inject(Auth);
    private readonly router = inject(Router);

    registerForm: FormGroup = this.fb.nonNullable.group(
        {
            name: [
                '',
                [
                    Validators.required,
                    Validators.minLength(2),
                    Validators.maxLength(50),
                    Validators.pattern(/^[a-zA-ZáéíóúüñÁÉÍÓÚÜÑ\s]+$/),
                ],
            ],
            userName: [
                '',
                [Validators.required, Validators.minLength(3), Validators.maxLength(30)],
            ],
            email: ['', [Validators.required, Validators.email]],
            password: [
                '',
                [
                    Validators.required,
                    Validators.minLength(10),
                    Validators.maxLength(20),
                    Validators.pattern(/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).+$/),
                ],
            ],
            confirmPassword: ['', [Validators.required]],
        },
        {
            validators: this.passwordMatchValidator,
        },
    );

    readonly serverError = signal<string | null>(null);
    readonly successMessage = signal<string | null>(null);
    readonly isSubmitting = signal(false);

    private passwordMatchValidator(form: AbstractControl): ValidationErrors | null {
        const password = form.get('password')?.value;
        const confirm = form.get('confirmPassword')?.value;
        if (password !== confirm) {
            form.get('confirmPassword')?.setErrors({ passwordMismatch: true });
            return { passwordMismatch: true };
        }
        return null;
    }

    get name() {
        return this.registerForm.get('name');
    }
    get userName() {
        return this.registerForm.get('userName');
    }
    get email() {
        return this.registerForm.get('email');
    }
    get password() {
        return this.registerForm.get('password');
    }
    get confirmPassword() {
        return this.registerForm.get('confirmPassword');
    }

    onSubmit(): void {
        if (this.registerForm.invalid) {
            this.registerForm.markAllAsTouched();
            return;
        }

        this.isSubmitting.set(true);
        this.serverError.set(null);
        this.successMessage.set(null);

        const payload = this.registerForm.value;

        this.authService.register(payload).subscribe({
            next: () => {
                this.successMessage.set('Registro exitoso! Redirigiendo...');
                this.isSubmitting.set(false);
                setTimeout(() => this.router.navigate(['/login']), 2000);
            },
            error: (err) => {
                this.isSubmitting.set(false);
                this.serverError.set(errorMessage(err));
            },
        });
    }
}
