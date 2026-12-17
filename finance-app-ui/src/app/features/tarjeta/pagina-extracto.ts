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
import { EMPTY, forkJoin, Observable, switchMap } from 'rxjs';
import { mensajeDeError } from '../../core/errores';
import { formatearFecha, formatearImporte } from '../../core/formato';
import { Cuenta, EstadoExtracto, Extracto, TipoCuenta } from '../../core/modelos';
import { slugsDeCuentas } from '../../core/slugs';
import { Cuentas } from '../../services/cuentas';
import { Tarjetas } from '../../services/tarjetas';
import { FormularioPago } from './formulario-pago';

interface DatosDelExtracto {
    readonly cuentas: Cuenta[];
    readonly extracto: Extracto;
}

/** Statement of a card: what it bills, until when it must be paid, and its payment. Opens the last one closed. */
@Component({
    selector: 'app-pagina-extracto',
    imports: [FormularioPago, RouterLink],
    templateUrl: './pagina-extracto.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PaginaExtracto implements OnInit {
    private readonly servicioDeCuentas = inject(Cuentas);
    private readonly tarjetas = inject(Tarjetas);

    /** URL segment of the account (see `slugsDeCuentas`). */
    readonly slug = input.required<string>();

    protected readonly cuentas = signal<Cuenta[]>([]);
    protected readonly extracto = signal<Extracto | null>(null);
    protected readonly cargando = signal(true);
    protected readonly ocupado = signal(false);
    protected readonly pagando = signal(false);
    protected readonly error = signal<string | null>(null);

    protected readonly cuenta = computed(() => {
        const slugs = slugsDeCuentas(this.cuentas());
        return this.cuentas().find(
            (c) => slugs.get(c.id) === this.slug() && c.tipo === TipoCuenta.Credito,
        );
    });

    protected readonly vista = computed(() => {
        const [cuenta, extracto] = [this.cuenta(), this.extracto()];
        if (cuenta === undefined || extracto === null) return null;
        const importe = (valor: number) => formatearImporte(valor, cuenta.moneda);
        const { estado, saldoAnterior } = extracto;
        return {
            corte: formatearFecha(extracto.corte),
            aviso: this.avisoDe(extracto, importe),
            alerta: estado === EstadoExtracto.Vencido,
            pendiente: importe(extracto.pendiente),
            datos: [
                ['Pago hasta', formatearFecha(extracto.fechaLimitePago)],
                ['Total del mes', importe(extracto.total)],
                ...(saldoAnterior > 0 ? [['Sin pagar de antes', importe(saldoAnterior)]] : []),
                ...(saldoAnterior < 0 ? [['Saldo a favor', importe(-saldoAnterior)]] : []),
                ['Pagado', importe(extracto.pagado)],
            ],
            cuotas: extracto.cuotas.map((cuota) => ({
                cuota,
                fecha: formatearFecha(cuota.fecha),
                numero: `${cuota.numero} de ${cuota.numeroCuotas}`,
                valor: importe(cuota.valor),
                interes: importe(cuota.interes),
                total: importe(cuota.total),
                saldoRestante: importe(cuota.saldoRestante),
            })),
            valorCuotas: importe(extracto.valorCuotas),
            intereses: importe(extracto.intereses),
            total: importe(extracto.total),
            puedePagar: estado !== EstadoExtracto.Abierto && extracto.pendiente > 0,
            // While it is open the interest can still change, so the API does not register it.
            faltanIntereses:
                estado !== EstadoExtracto.Abierto &&
                extracto.intereses !== extracto.interesesRegistrados,
        };
    });

    ngOnInit(): void {
        this.servicioDeCuentas
            .listar()
            .pipe(
                switchMap((cuentas) => {
                    this.cuentas.set(cuentas);
                    const cuenta = this.cuenta();
                    return cuenta === undefined ? EMPTY : this.tarjetas.extracto(cuenta.id);
                }),
            )
            .subscribe({
                next: (extracto) => this.extracto.set(extracto),
                error: (error: unknown) => {
                    this.error.set(mensajeDeError(error));
                    this.cargando.set(false);
                },
                complete: () => this.cargando.set(false),
            });
    }

    /** Shows the statement of another date. */
    protected abrir(cuenta: Cuenta, corte: string): void {
        this.pagando.set(false);
        this.ejecutar(this.tarjetas.extracto(cuenta.id, corte), (e) => this.extracto.set(e));
    }

    protected registrarIntereses(cuenta: Cuenta, { corte }: Extracto): void {
        this.ejecutar(this.tarjetas.registrarIntereses(cuenta.id, corte), (e) =>
            this.extracto.set(e),
        );
    }

    /** The balances of the accounts changed as well. */
    protected pagado(cuenta: Cuenta, { corte }: Extracto): void {
        this.pagando.set(false);
        const datos: Observable<DatosDelExtracto> = forkJoin({
            cuentas: this.servicioDeCuentas.listar(),
            extracto: this.tarjetas.extracto(cuenta.id, corte),
        });
        this.ejecutar(datos, ({ cuentas, extracto }) => {
            this.cuentas.set(cuentas);
            this.extracto.set(extracto);
        });
    }

    private avisoDe(extracto: Extracto, importe: (valor: number) => string): string {
        const limite = formatearFecha(extracto.fechaLimitePago);
        switch (extracto.estado) {
            case EstadoExtracto.Abierto:
                return `Este corte todavía no ha cerrado: cierra el ${formatearFecha(extracto.corte)} y puede cambiar.`;
            case EstadoExtracto.Pagado:
                return 'No queda nada por pagar de este corte.';
            case EstadoExtracto.Vencido:
                return `Venció el ${limite} y faltan ${importe(extracto.pendiente)} por pagar.`;
            case EstadoExtracto.Pendiente:
                return extracto.pagado > 0
                    ? `Lo pagado es menor que el total: faltan ${importe(extracto.pendiente)} a más tardar el ${limite}.`
                    : `Paga ${importe(extracto.pendiente)} a más tardar el ${limite}.`;
        }
    }

    private ejecutar<R>(accion: Observable<R>, alTerminar: (resultado: R) => void): void {
        this.ocupado.set(true);
        this.error.set(null);
        accion.subscribe({
            next: (resultado) => {
                this.ocupado.set(false);
                alTerminar(resultado);
            },
            error: (error: unknown) => {
                this.ocupado.set(false);
                this.error.set(mensajeDeError(error));
            },
        });
    }
}
