import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { errorDeCampo, mensajeDeError } from '../../core/errores';
import { nombreCompleto, textoOpcional } from '../../core/formato';
import { Persona } from '../../core/modelos';
import { textoObligatorio } from '../../core/validadores';
import { Personas } from '../../services/personas';

const LONGITUD_MAXIMA = 50;

/** Account holders: list, and one form to create or edit. */
@Component({
    selector: 'app-titulares',
    imports: [ReactiveFormsModule],
    templateUrl: './titulares.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Titulares {
    private readonly personas = inject(Personas);

    protected readonly form = inject(NonNullableFormBuilder).group({
        nombre: ['', [textoObligatorio, Validators.maxLength(LONGITUD_MAXIMA)]],
        segundoNombre: ['', Validators.maxLength(LONGITUD_MAXIMA)],
        primerApellido: ['', [textoObligatorio, Validators.maxLength(LONGITUD_MAXIMA)]],
        segundoApellido: ['', Validators.maxLength(LONGITUD_MAXIMA)],
    });
    /** `undefined` while loading. */
    protected readonly lista = signal<Persona[] | undefined>(undefined);
    protected readonly editando = signal<Persona | null>(null);
    protected readonly error = signal<string | null>(null);
    protected readonly enviando = signal(false);
    protected readonly errorDe = errorDeCampo;
    protected readonly nombreCompleto = nombreCompleto;

    constructor() {
        this.cargar();
    }

    protected editar(persona: Persona): void {
        this.editando.set(persona);
        this.error.set(null);
        this.form.reset({
            nombre: persona.nombre,
            segundoNombre: persona.segundoNombre ?? '',
            primerApellido: persona.primerApellido,
            segundoApellido: persona.segundoApellido ?? '',
        });
    }

    protected cancelar(): void {
        this.editando.set(null);
        this.error.set(null);
        this.form.reset();
    }

    protected guardar(): void {
        this.form.markAllAsTouched();
        if (this.form.invalid || this.enviando()) return;

        const valor = this.form.getRawValue();
        this.enviando.set(true);
        this.error.set(null);
        this.personas
            .guardar(
                {
                    nombre: valor.nombre,
                    segundoNombre: textoOpcional(valor.segundoNombre),
                    primerApellido: valor.primerApellido,
                    segundoApellido: textoOpcional(valor.segundoApellido),
                },
                this.editando()?.id,
            )
            .subscribe({
                next: () => {
                    this.enviando.set(false);
                    this.cancelar();
                    this.cargar();
                },
                error: (error: unknown) => {
                    this.enviando.set(false);
                    this.error.set(mensajeDeError(error));
                },
            });
    }

    protected eliminar(persona: Persona): void {
        if (!confirm(`¿Eliminar a ${nombreCompleto(persona)}?`)) return;
        this.error.set(null);
        this.personas.eliminar(persona.id).subscribe({
            next: () => {
                if (this.editando()?.id === persona.id) this.cancelar();
                this.cargar();
            },
            error: (error: unknown) => this.error.set(mensajeDeError(error)),
        });
    }

    private cargar(): void {
        this.personas.listar().subscribe({
            next: (personas) => this.lista.set(personas),
            error: (error: unknown) => {
                this.lista.update((lista) => lista ?? []);
                this.error.set(mensajeDeError(error));
            },
        });
    }
}
