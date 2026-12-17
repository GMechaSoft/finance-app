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
import { hoyIso, textoOpcional } from '../../core/formato';
import { Compra, Tarjeta } from '../../core/modelos';
import { dosDecimales, textoObligatorio } from '../../core/validadores';
import { CategoriasYConceptos } from '../../services/clasificacion';
import { Compras } from '../../services/compras';
import { CamposClasificacion } from '../cuentas/campos-clasificacion';

/** Registers a purchase or a cash advance of a card, or corrects one. */
@Component({
    selector: 'app-formulario-compra',
    imports: [CamposClasificacion, ReactiveFormsModule],
    templateUrl: './formulario-compra.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FormularioCompra implements OnInit {
    private readonly compras = inject(Compras);
    private readonly fb = inject(FormBuilder);

    readonly cuentaId = input.required<string>();
    readonly tarjeta = input.required<Tarjeta>();
    readonly clasificacion = input.required<CategoriasYConceptos>();
    /** Purchase to correct; `null` to register one. Read once: create the component again for another one. */
    readonly compra = input<Compra | null>(null);
    /** The purchase was stored, so the balance of the card changed. */
    readonly guardada = output<void>();
    readonly cancelada = output<void>();

    protected readonly form = this.fb.group({
        fecha: this.fb.nonNullable.control(hoyIso(), Validators.required),
        descripcion: this.fb.nonNullable.control('', [textoObligatorio, Validators.maxLength(500)]),
        valor: this.fb.control<number | null>(null, [
            Validators.required,
            Validators.min(0.01),
            dosDecimales,
        ]),
        numeroCuotas: this.fb.control<number | null>(1, [
            Validators.required,
            Validators.min(1),
            Validators.max(120),
        ]),
        esAvance: this.fb.nonNullable.control(false),
        tasaMensual: this.fb.control<number | null>(null, [Validators.required, Validators.min(0)]),
        radicado: this.fb.nonNullable.control('', Validators.maxLength(50)),
        categoriaId: this.fb.control<string | null>(null),
        conceptoId: this.fb.control<string | null>(null),
    });
    protected readonly error = signal<string | null>(null);
    protected readonly enviando = signal(false);
    protected readonly errorDe = errorDeCampo;

    ngOnInit(): void {
        const compra = this.compra();
        if (compra !== null) {
            this.form.reset({
                ...compra,
                descripcion: compra.descripcion ?? '',
                radicado: compra.radicado ?? '',
            });
        }
        // A new one, or a debit registered as a plain movement: it takes the rate of the card.
        if (this.form.value.tasaMensual === null) this.tomarTasaDeLaTarjeta();
    }

    /** Purchases and advances have different rates. */
    protected tomarTasaDeLaTarjeta(): void {
        const { tasaCompras, tasaAvances } = this.tarjeta();
        const tasa = this.form.getRawValue().esAvance ? tasaAvances : tasaCompras;
        this.form.controls.tasaMensual.setValue(tasa.mensualVencida);
    }

    protected guardar(): void {
        this.form.markAllAsTouched();
        if (this.form.invalid || this.enviando()) return;

        const { valor, numeroCuotas, ...resto } = this.form.getRawValue();
        // Already validated as required; the check is for the compiler.
        if (valor === null || numeroCuotas === null) return;

        this.enviando.set(true);
        this.error.set(null);
        this.compras
            .guardar(
                this.cuentaId(),
                { ...resto, valor, numeroCuotas, radicado: textoOpcional(resto.radicado) },
                this.compra()?.id,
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
