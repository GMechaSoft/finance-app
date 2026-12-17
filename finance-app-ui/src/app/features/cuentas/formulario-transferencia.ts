import {
    ChangeDetectionStrategy,
    Component,
    computed,
    inject,
    input,
    output,
    signal,
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { errorDeCampo, mensajeDeError } from '../../core/errores';
import { hoyIso, textoOpcional, TIPO_CUENTA } from '../../core/formato';
import { Cuenta, EntidadFinanciera } from '../../core/modelos';
import { dosDecimales } from '../../core/validadores';
import { Notas } from '../../services/notas';

/** Moves money from an account to another one of the user; towards a card or a loan it is a payment. */
@Component({
    selector: 'app-formulario-transferencia',
    imports: [ReactiveFormsModule],
    templateUrl: './formulario-transferencia.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FormularioTransferencia {
    private readonly notas = inject(Notas);
    private readonly fb = inject(FormBuilder);

    readonly origen = input.required<Cuenta>();
    /** Every account of the user. */
    readonly cuentas = input.required<Cuenta[]>();
    readonly entidades = input.required<EntidadFinanciera[]>();
    /** The transfer was stored, so the balances changed. */
    readonly guardada = output<void>();
    readonly cancelada = output<void>();

    /** The other accounts in the same currency. Names may repeat, so the entity and the type tell them apart. */
    protected readonly destinos = computed(() =>
        this.cuentas()
            .filter((c) => c.id !== this.origen().id && c.moneda === this.origen().moneda)
            .map((c) => ({
                id: c.id,
                etiqueta: [
                    c.nombre,
                    ...this.entidades()
                        .filter((e) => e.id === c.idEntidadFinanciera)
                        .map((e) => e.nombre),
                    TIPO_CUENTA[c.tipo],
                ].join(' · '),
            })),
    );
    protected readonly form = this.fb.group({
        cuentaDestinoId: this.fb.control<string | null>(null, Validators.required),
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
    protected readonly errorDe = errorDeCampo;

    protected guardar(): void {
        this.form.markAllAsTouched();
        if (this.form.invalid || this.enviando()) return;

        const { cuentaDestinoId, valor, fecha, comentario } = this.form.getRawValue();
        // Already validated as required; the check is for the compiler.
        if (cuentaDestinoId === null || valor === null) return;

        this.enviando.set(true);
        this.error.set(null);
        this.notas
            .transferir({
                cuentaOrigenId: this.origen().id,
                cuentaDestinoId,
                valor,
                fecha,
                comentario: textoOpcional(comentario),
            })
            .subscribe({
                next: () => this.guardada.emit(),
                error: (error: unknown) => {
                    this.error.set(mensajeDeError(error));
                    this.enviando.set(false);
                },
            });
    }
}
