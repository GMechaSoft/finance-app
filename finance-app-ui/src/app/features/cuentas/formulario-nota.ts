import {
    ChangeDetectionStrategy,
    Component,
    inject,
    input,
    OnInit,
    output,
    signal,
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { errorDeCampo, mensajeDeError } from '../../core/errores';
import { hoyIso, opciones, textoOpcional, TIPO_NOTA } from '../../core/formato';
import { Nota, TipoNota } from '../../core/modelos';
import { dosDecimales } from '../../core/validadores';
import { Notas } from '../../services/notas';

/** Registers a movement on an account, or corrects an existing one. */
@Component({
    selector: 'app-formulario-nota',
    imports: [ReactiveFormsModule],
    templateUrl: './formulario-nota.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FormularioNota implements OnInit {
    private readonly notas = inject(Notas);
    private readonly fb = inject(FormBuilder);

    readonly cuentaId = input.required<string>();
    /** Movement to correct; `null` to register one. Read once: create the component again for another one. */
    readonly nota = input<Nota | null>(null);
    /** The movement was stored, so the balance changed. */
    readonly guardada = output<void>();
    readonly cancelada = output<void>();

    protected readonly form = this.fb.group({
        tipo: this.fb.nonNullable.control<TipoNota>(TipoNota.Debito),
        valor: this.fb.control<number | null>(null, [
            Validators.required,
            Validators.min(0.01),
            dosDecimales,
        ]),
        fecha: this.fb.nonNullable.control(hoyIso(), Validators.required),
        comentario: this.fb.nonNullable.control('', Validators.maxLength(500)),
    });
    protected readonly error = signal<string | null>(null);
    protected readonly enviando = signal(false);
    protected readonly tipos = opciones(TIPO_NOTA);
    protected readonly errorDe = errorDeCampo;

    ngOnInit(): void {
        const nota = this.nota();
        if (nota !== null) this.form.reset({ ...nota, comentario: nota.comentario ?? '' });
    }

    protected guardar(): void {
        this.form.markAllAsTouched();
        if (this.form.invalid || this.enviando()) return;

        const { valor, ...resto } = this.form.getRawValue();
        // Already validated as required; the check is for the compiler.
        if (valor === null) return;

        this.enviando.set(true);
        this.error.set(null);
        this.notas
            .guardar(
                {
                    ...resto,
                    valor,
                    comentario: textoOpcional(resto.comentario),
                    cuentaId: this.cuentaId(),
                },
                this.nota()?.id,
            )
            .subscribe({
                next: () => this.guardada.emit(),
                error: (error: unknown) => {
                    this.error.set(mensajeDeError(error));
                    this.enviando.set(false);
                },
            });
    }
}
