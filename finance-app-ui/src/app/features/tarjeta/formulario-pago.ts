import {
    ChangeDetectionStrategy,
    Component,
    computed,
    inject,
    input,
    OnInit,
    output,
    signal,
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { errorDeCampo, mensajeDeError } from '../../core/errores';
import { formatearFecha, formatearImporte, hoyIso } from '../../core/formato';
import { Cuenta, Extracto, TipoCuenta } from '../../core/modelos';
import { dosDecimales } from '../../core/validadores';
import { Notas } from '../../services/notas';

/** Pays a statement: a transfer from another account of the user to the card. */
@Component({
    selector: 'app-formulario-pago',
    imports: [ReactiveFormsModule],
    templateUrl: './formulario-pago.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FormularioPago implements OnInit {
    private readonly notas = inject(Notas);
    private readonly fb = inject(FormBuilder);

    readonly tarjeta = input.required<Cuenta>();
    /** Every account of the user. */
    readonly cuentas = input.required<Cuenta[]>();
    readonly extracto = input.required<Extracto>();
    /** The transfer was stored. */
    readonly guardado = output<void>();
    readonly cancelado = output<void>();

    /** Accounts with own money in the currency of the card. */
    protected readonly origenes = computed(() =>
        this.cuentas()
            .filter((c) => c.moneda === this.tarjeta().moneda && !DEUDAS.includes(c.tipo))
            .map((c) => ({
                id: c.id,
                etiqueta: `${c.nombre} · ${formatearImporte(c.saldo, c.moneda)}`,
            })),
    );
    protected readonly form = this.fb.group({
        cuentaOrigenId: this.fb.control<string | null>(null, Validators.required),
        valor: this.fb.control<number | null>(null, [
            Validators.required,
            Validators.min(0.01),
            dosDecimales,
        ]),
        fecha: this.fb.nonNullable.control(hoyIso(), Validators.required),
    });
    protected readonly error = signal<string | null>(null);
    protected readonly enviando = signal(false);
    protected readonly errorDe = errorDeCampo;

    ngOnInit(): void {
        this.form.controls.valor.setValue(this.extracto().pendiente);
        const origenes = this.origenes();
        if (origenes.length === 1) this.form.controls.cuentaOrigenId.setValue(origenes[0].id);
    }

    protected guardar(): void {
        this.form.markAllAsTouched();
        if (this.form.invalid || this.enviando()) return;

        const { cuentaOrigenId, valor, fecha } = this.form.getRawValue();
        // Already validated as required; the check is for the compiler.
        if (cuentaOrigenId === null || valor === null) return;

        this.enviando.set(true);
        this.error.set(null);
        this.notas
            .transferir({
                cuentaOrigenId,
                cuentaDestinoId: this.tarjeta().id,
                valor,
                fecha,
                comentario: `Pago del extracto del ${formatearFecha(this.extracto().corte)}`,
            })
            .subscribe({
                next: () => this.guardado.emit(),
                error: (error: unknown) => {
                    this.error.set(mensajeDeError(error));
                    this.enviando.set(false);
                },
            });
    }
}

const DEUDAS: readonly TipoCuenta[] = [TipoCuenta.Credito, TipoCuenta.Deuda];
