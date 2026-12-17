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
import { opciones, TIPO_TASA } from '../../core/formato';
import { Cuenta, Tarjeta, TipoTasa } from '../../core/modelos';
import { dosDecimales } from '../../core/validadores';
import { Tarjetas } from '../../services/tarjetas';

/** Days, credit limit and rates of a card. Each rate is typed as annual or monthly; the API computes the other. */
@Component({
    selector: 'app-formulario-tarjeta',
    imports: [ReactiveFormsModule],
    templateUrl: './formulario-tarjeta.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FormularioTarjeta implements OnInit {
    private readonly tarjetas = inject(Tarjetas);
    private readonly fb = inject(FormBuilder);

    readonly cuenta = input.required<Cuenta>();
    /** Current data; `null` the first time. Read once. */
    readonly tarjeta = input<Tarjeta | null>(null);
    readonly guardada = output<Tarjeta>();
    readonly cancelada = output<void>();

    protected readonly form = this.fb.group({
        diaCorte: this.fb.control<number | null>(null, DIA),
        diaLimitePago: this.fb.control<number | null>(null, DIA),
        cupo: this.fb.control<number | null>(null, [
            Validators.required,
            Validators.min(0.01),
            dosDecimales,
        ]),
        tasaCompras: this.fb.control<number | null>(null, TASA),
        tipoTasaCompras: this.fb.nonNullable.control<TipoTasa>(TipoTasa.EfectivaAnual),
        tasaAvances: this.fb.control<number | null>(null, TASA),
        tipoTasaAvances: this.fb.nonNullable.control<TipoTasa>(TipoTasa.EfectivaAnual),
    });
    protected readonly error = signal<string | null>(null);
    protected readonly enviando = signal(false);
    protected readonly tipos = opciones(TIPO_TASA);
    protected readonly errorDe = errorDeCampo;

    ngOnInit(): void {
        const tarjeta = this.tarjeta();
        if (tarjeta === null) {
            // The account already has a statement date.
            this.form.controls.diaCorte.setValue(Number(this.cuenta().fechaCorte.slice(8)));
            return;
        }
        this.form.patchValue({
            diaCorte: tarjeta.diaCorte,
            diaLimitePago: tarjeta.diaLimitePago,
            cupo: tarjeta.cupo,
            tasaCompras: tarjeta.tasaCompras.efectivaAnual,
            tasaAvances: tarjeta.tasaAvances.efectivaAnual,
        });
    }

    protected guardar(): void {
        this.form.markAllAsTouched();
        if (this.form.invalid || this.enviando()) return;

        const { diaCorte, diaLimitePago, cupo, ...tasas } = this.form.getRawValue();
        const { tasaCompras, tasaAvances } = tasas;
        // Already validated as required; the check is for the compiler.
        if (diaCorte === null || diaLimitePago === null || cupo === null) return;
        if (tasaCompras === null || tasaAvances === null) return;

        this.enviando.set(true);
        this.error.set(null);
        this.tarjetas
            .guardar(this.cuenta().id, {
                diaCorte,
                diaLimitePago,
                cupo,
                tasaCompras: { valor: tasaCompras, tipo: tasas.tipoTasaCompras },
                tasaAvances: { valor: tasaAvances, tipo: tasas.tipoTasaAvances },
            })
            .subscribe({
                next: (tarjeta) => this.guardada.emit(tarjeta),
                error: (error: unknown) => {
                    this.error.set(mensajeDeError(error));
                    this.enviando.set(false);
                },
            });
    }
}

const DIA = [Validators.required, Validators.min(1), Validators.max(31)];
const TASA = [Validators.required, Validators.min(0), Validators.max(100)];
