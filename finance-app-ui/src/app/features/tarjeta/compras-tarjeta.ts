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
import { forkJoin } from 'rxjs';
import { describirClasificacion } from '../../core/clasificacion';
import { mensajeDeError } from '../../core/errores';
import { formatearFecha, formatearImporte } from '../../core/formato';
import { Compra, Cuenta, Tarjeta } from '../../core/modelos';
import { CategoriasYConceptos, Clasificacion } from '../../services/clasificacion';
import { Compras } from '../../services/compras';
import { Notas } from '../../services/notas';
import { FormularioCompra } from './formulario-compra';

/** Purchases and cash advances of a card, with the instalments of each one. */
@Component({
    selector: 'app-compras-tarjeta',
    imports: [FormularioCompra],
    templateUrl: './compras-tarjeta.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ComprasTarjeta implements OnInit {
    private readonly servicio = inject(Compras);
    private readonly notas = inject(Notas);
    private readonly servicioDeClasificacion = inject(Clasificacion);

    readonly cuenta = input.required<Cuenta>();
    readonly tarjeta = input.required<Tarjeta>();
    /** A purchase changed, so the available limit did too. */
    readonly cambio = output<void>();

    private readonly compras = signal<Compra[]>([]);
    protected readonly clasificacion = signal<CategoriasYConceptos>({
        categorias: [],
        conceptos: [],
    });
    protected readonly cargando = signal(true);
    protected readonly ocupado = signal(false);
    protected readonly error = signal<string | null>(null);
    /** Purchase in the form: one being corrected, `null` for a new one, `undefined` with the form closed. */
    protected readonly enFormulario = signal<Compra | null | undefined>(undefined);
    /** Id of the purchase whose instalments are shown. */
    protected readonly abierta = signal<string | null>(null);

    protected readonly filas = computed(() => {
        const { categorias, conceptos } = this.clasificacion();
        return this.compras().map((compra) => ({
            compra,
            detalle: [
                formatearFecha(compra.fecha),
                compra.esAvance ? 'Avance' : '',
                describirClasificacion(compra, categorias, conceptos),
                compra.radicado === null ? '' : `Radicado ${compra.radicado}`,
            ]
                .filter((parte) => parte !== '')
                .join(' · '),
            valor: this.importe(compra.valor),
            cuotas: `${compra.cuotasFacturadas} de ${compra.numeroCuotas}`,
            valorCuota: this.importe(compra.valorCuota),
            saldo: this.importe(compra.saldo),
            interes: this.importe(compra.interesTotal),
        }));
    });

    /** Instalments of the open purchase. */
    protected readonly plan = computed(() => {
        const compra = this.compras().find((c) => c.id === this.abierta());
        if (compra === undefined) return null;
        return {
            titulo: compra.descripcion ?? 'Movimiento sin descripción',
            cuotas: compra.cuotas.map((cuota) => ({
                numero: cuota.numero,
                corte: formatearFecha(cuota.corte),
                saldo: this.importe(cuota.saldo),
                valor: this.importe(cuota.valor),
                interes: this.importe(cuota.interes),
                total: this.importe(cuota.total),
            })),
        };
    });

    ngOnInit(): void {
        this.leer();
    }

    protected guardada(): void {
        this.enFormulario.set(undefined);
        this.leer();
        this.cambio.emit();
    }

    protected alternar(compra: Compra): void {
        this.abierta.update((id) => (id === compra.id ? null : compra.id));
    }

    protected eliminar(compra: Compra): void {
        if (!confirm(`¿Eliminar ${compra.descripcion ?? 'este movimiento'}? El saldo se ajusta.`))
            return;
        this.ocupado.set(true);
        this.error.set(null);
        this.notas.eliminar(compra.id).subscribe({
            next: () => this.guardada(),
            error: (error: unknown) => this.fallar(error),
        });
    }

    private leer(): void {
        this.ocupado.set(true);
        forkJoin({
            compras: this.servicio.listar(this.cuenta().id),
            clasificacion: this.servicioDeClasificacion.listar(),
        }).subscribe({
            next: ({ compras, clasificacion }) => {
                this.compras.set(compras);
                this.clasificacion.set(clasificacion);
                this.cargando.set(false);
                this.ocupado.set(false);
            },
            error: (error: unknown) => this.fallar(error),
        });
    }

    private fallar(error: unknown): void {
        this.error.set(mensajeDeError(error));
        this.cargando.set(false);
        this.ocupado.set(false);
    }

    private importe(valor: number): string {
        return formatearImporte(valor, this.cuenta().moneda);
    }
}
