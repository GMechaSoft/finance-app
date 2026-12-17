import {
    ChangeDetectionStrategy,
    Component,
    computed,
    inject,
    input,
    OnInit,
    signal,
} from '@angular/core';
import { RouterLink } from '@angular/router';
import { map, Observable, of, switchMap } from 'rxjs';
import { mensajeDeError } from '../../core/errores';
import { formatearFecha, formatearImporte, formatearTasa } from '../../core/formato';
import { Cuenta, Tarjeta, Tasa, TipoCuenta } from '../../core/modelos';
import { slugsDeCuentas } from '../../core/slugs';
import { Cuentas } from '../../services/cuentas';
import { Tarjetas } from '../../services/tarjetas';
import { ComprasTarjeta } from './compras-tarjeta';
import { FormularioTarjeta } from './formulario-tarjeta';

/** Credit card of an account: its days, limit and rates, and its purchases. */
@Component({
    selector: 'app-pagina-tarjeta',
    imports: [ComprasTarjeta, FormularioTarjeta, RouterLink],
    templateUrl: './pagina-tarjeta.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PaginaTarjeta implements OnInit {
    private readonly cuentas = inject(Cuentas);
    private readonly tarjetas = inject(Tarjetas);

    /** URL segment of the account (see `slugsDeCuentas`). */
    readonly slug = input.required<string>();

    protected readonly cuenta = signal<Cuenta | null>(null);
    protected readonly tarjeta = signal<Tarjeta | null>(null);
    protected readonly cargando = signal(true);
    protected readonly editando = signal(false);
    protected readonly ocupado = signal(false);
    protected readonly error = signal<string | null>(null);

    protected readonly resumen = computed(() => {
        const [cuenta, tarjeta] = [this.cuenta(), this.tarjeta()];
        if (cuenta === null || tarjeta === null) return null;
        return {
            sobregirada: tarjeta.cupoDisponible < 0,
            cupoDisponible: formatearImporte(tarjeta.cupoDisponible, cuenta.moneda),
            datos: [
                ['Cupo', formatearImporte(tarjeta.cupo, cuenta.moneda)],
                ['Deuda', formatearImporte(tarjeta.saldoAdeudado, cuenta.moneda)],
                ['Próximo corte', formatearFecha(tarjeta.proximoCorte)],
                ['Pago hasta', formatearFecha(tarjeta.proximoLimitePago)],
                ['Tasa de compras', describirTasa(tarjeta.tasaCompras)],
                ['Tasa de avances', describirTasa(tarjeta.tasaAvances)],
            ],
        };
    });

    ngOnInit(): void {
        this.cuentas
            .listar()
            .pipe(
                switchMap((cuentas) => {
                    const slugs = slugsDeCuentas(cuentas);
                    const cuenta = cuentas.find(
                        (c) => slugs.get(c.id) === this.slug() && c.tipo === TipoCuenta.Credito,
                    );
                    return cuenta === undefined ? of(null) : this.leer(cuenta);
                }),
            )
            .subscribe({
                next: (datos) => {
                    this.cuenta.set(datos?.cuenta ?? null);
                    this.tarjeta.set(datos?.tarjeta ?? null);
                    this.cargando.set(false);
                },
                error: (error: unknown) => {
                    this.error.set(mensajeDeError(error));
                    this.cargando.set(false);
                },
            });
    }

    protected guardada(tarjeta: Tarjeta): void {
        this.tarjeta.set(tarjeta);
        this.editando.set(false);
    }

    /** Reads the available limit again. */
    protected refrescar(cuenta: Cuenta): void {
        this.tarjetas.obtener(cuenta.id).subscribe({
            next: (tarjeta) => this.tarjeta.set(tarjeta),
            error: (error: unknown) => this.error.set(mensajeDeError(error)),
        });
    }

    protected quitarDatos(cuenta: Cuenta): void {
        if (!confirm('¿Quitar los datos de la tarjeta? La cuenta y sus movimientos se conservan.'))
            return;
        this.ocupado.set(true);
        this.error.set(null);
        this.tarjetas.eliminar(cuenta.id).subscribe({
            next: () => {
                this.ocupado.set(false);
                this.tarjeta.set(null);
            },
            error: (error: unknown) => {
                this.ocupado.set(false);
                this.error.set(mensajeDeError(error));
            },
        });
    }

    private leer(cuenta: Cuenta): Observable<{ cuenta: Cuenta; tarjeta: Tarjeta | null }> {
        return this.tarjetas.obtener(cuenta.id).pipe(map((tarjeta) => ({ cuenta, tarjeta })));
    }
}

const describirTasa = ({ efectivaAnual, mensualVencida }: Tasa): string =>
    `${formatearTasa(efectivaAnual)} EA · ${formatearTasa(mensualVencida)} MV`;
