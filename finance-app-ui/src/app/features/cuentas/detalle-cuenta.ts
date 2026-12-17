import {
    ChangeDetectionStrategy,
    Component,
    computed,
    inject,
    input,
    OnInit,
    signal,
} from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { forkJoin, Observable, of, switchMap } from 'rxjs';
import { describirClasificacion } from '../../core/clasificacion';
import { mensajeDeError } from '../../core/errores';
import { formatearFecha, formatearImporte, TIPO_CUENTA } from '../../core/formato';
import { Cuenta, EntidadFinanciera, Nota, Tarjeta, TipoCuenta, TipoNota } from '../../core/modelos';
import { slugsDeCuentas } from '../../core/slugs';
import { CategoriasYConceptos, Clasificacion } from '../../services/clasificacion';
import { Cuentas } from '../../services/cuentas';
import { Notas } from '../../services/notas';
import { Tarjetas } from '../../services/tarjetas';
import { FormularioNota } from './formulario-nota';
import { FormularioTransferencia } from './formulario-transferencia';

interface DatosDeLaCuenta {
    readonly cuenta: Cuenta;
    readonly notas: Nota[];
    readonly tarjeta: Tarjeta | null;
}

/** Account with its balance and movements, newest first. */
@Component({
    selector: 'app-detalle-cuenta',
    imports: [FormularioNota, FormularioTransferencia, RouterLink],
    templateUrl: './detalle-cuenta.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DetalleCuenta implements OnInit {
    private readonly cuentas = inject(Cuentas);
    private readonly notas = inject(Notas);
    private readonly clasificacion = inject(Clasificacion);
    private readonly tarjetas = inject(Tarjetas);
    private readonly router = inject(Router);

    /** URL segment of the account (see `slugsDeCuentas`). */
    readonly slug = input.required<string>();

    protected readonly cuenta = signal<Cuenta | null>(null);
    /** Only for a credit card whose data is stored. */
    private readonly tarjeta = signal<Tarjeta | null>(null);
    protected readonly todas = signal<Cuenta[]>([]);
    protected readonly entidades = signal<EntidadFinanciera[]>([]);
    protected readonly clasificaciones = signal<CategoriasYConceptos>({
        categorias: [],
        conceptos: [],
    });
    private readonly listaDeNotas = signal<Nota[]>([]);
    protected readonly cargando = signal(true);
    protected readonly ocupado = signal(false);
    protected readonly error = signal<string | null>(null);
    protected readonly aviso = signal<string | null>(null);
    /** Movement in the form: one being corrected, `null` for a new one, `undefined` with the form closed. */
    protected readonly enFormulario = signal<Nota | null | undefined>(undefined);

    protected readonly transfiriendo = signal(false);

    protected readonly resumen = computed(() => {
        const cuenta = this.cuenta();
        if (cuenta === null) return null;
        const tarjeta = this.tarjeta();
        const entidad = this.entidades().find((e) => e.id === cuenta.idEntidadFinanciera);
        return {
            saldo: formatearImporte(cuenta.saldo, cuenta.moneda),
            saldoInicial: formatearImporte(cuenta.saldoInicial, cuenta.moneda),
            tipo: TIPO_CUENTA[cuenta.tipo],
            entidad: entidad?.nombre,
            esTarjeta: cuenta.tipo === TipoCuenta.Credito,
            cupoDisponible: tarjeta && formatearImporte(tarjeta.cupoDisponible, cuenta.moneda),
            fechaCorte: formatearFecha(tarjeta?.proximoCorte ?? cuenta.fechaCorte),
        };
    });

    protected readonly movimientos = computed(() => {
        const cuenta = this.cuenta();
        if (cuenta === null) return [];
        const { categorias, conceptos } = this.clasificaciones();
        return this.listaDeNotas().map((nota) => {
            const sale = nota.tipo === TipoNota.Debito;
            return {
                nota,
                fecha: formatearFecha(nota.fecha),
                transferencia: this.describirTransferencia(nota),
                clasificacion: describirClasificacion(nota, categorias, conceptos),
                sale,
                importe: (sale ? '−' : '+') + formatearImporte(nota.valor, cuenta.moneda),
            };
        });
    });

    ngOnInit(): void {
        forkJoin({
            cuentas: this.cuentas.listar(),
            entidades: this.cuentas.entidades(),
            clasificaciones: this.clasificacion.listar(),
        })
            .pipe(
                switchMap(({ cuentas, entidades, clasificaciones }) => {
                    this.entidades.set(entidades);
                    this.todas.set(cuentas);
                    this.clasificaciones.set(clasificaciones);
                    const slugs = slugsDeCuentas(cuentas);
                    const cuenta = cuentas.find((c) => slugs.get(c.id) === this.slug());
                    if (cuenta === undefined) return [];
                    return this.leer(cuenta);
                }),
            )
            .subscribe({
                next: (datos) => this.mostrar(datos),
                error: (error: unknown) => {
                    this.error.set(mensajeDeError(error));
                    this.cargando.set(false);
                },
                complete: () => this.cargando.set(false),
            });
    }

    protected recalcular(cuenta: Cuenta): void {
        this.ejecutar(this.cuentas.recalcularSaldo(cuenta.id), (recalculada) => {
            const aviso =
                recalculada.saldo === cuenta.saldo
                    ? 'El saldo ya coincide con los movimientos.'
                    : `Saldo corregido: era ${formatearImporte(cuenta.saldo, cuenta.moneda)}.`;
            this.refrescar(recalculada, aviso);
        });
    }

    /** Opens the movement form: one to correct, or `null` for a new one. */
    protected abrirNota(nota: Nota | null): void {
        this.transfiriendo.set(false);
        this.enFormulario.set(nota);
    }

    protected abrirTransferencia(): void {
        this.enFormulario.set(undefined);
        this.transfiriendo.set(true);
    }

    protected cambioGuardado(cuenta: Cuenta): void {
        this.enFormulario.set(undefined);
        this.transfiriendo.set(false);
        this.refrescar(cuenta);
    }

    protected eliminarNota(cuenta: Cuenta, nota: Nota): void {
        const pregunta =
            nota.transferenciaId === null
                ? '¿Eliminar este movimiento? El saldo se ajusta.'
                : '¿Eliminar esta transferencia? Se elimina en las dos cuentas y sus saldos se ajustan.';
        if (!confirm(pregunta)) return;
        this.ejecutar(this.notas.eliminar(nota.id), () => {
            if (this.enFormulario()?.id === nota.id) this.enFormulario.set(undefined);
            this.refrescar(cuenta);
        });
    }

    protected eliminarCuenta(cuenta: Cuenta): void {
        if (!confirm(`¿Eliminar la cuenta ${cuenta.nombre}?`)) return;
        this.ejecutar(
            this.cuentas.eliminar(cuenta.id),
            () => void this.router.navigateByUrl('/cuentas'),
        );
    }

    /** "Transferencia a Tarjeta Visa", or nothing for any other movement. */
    private describirTransferencia(nota: Nota): string {
        if (nota.transferenciaId === null) return '';
        const otra = this.todas().find((c) => c.id === nota.cuentaContraparteId);
        return ['Transferencia', nota.tipo === TipoNota.Debito ? 'a' : 'desde', otra?.nombre]
            .filter((parte) => parte !== undefined)
            .join(' ');
    }

    private refrescar(cuenta: Cuenta, aviso: string | null = null): void {
        this.ejecutar(this.leer(cuenta), (datos) => {
            this.mostrar(datos);
            this.aviso.set(aviso);
        });
    }

    private leer({ id, tipo }: Cuenta): Observable<DatosDeLaCuenta> {
        return forkJoin({
            cuenta: this.cuentas.obtener(id),
            notas: this.cuentas.notas(id),
            tarjeta: tipo === TipoCuenta.Credito ? this.tarjetas.obtener(id) : of(null),
        });
    }

    private mostrar({ cuenta, notas, tarjeta }: DatosDeLaCuenta): void {
        this.cuenta.set(cuenta);
        this.listaDeNotas.set(notas);
        this.tarjeta.set(tarjeta);
    }

    /** Runs an action with the buttons disabled and shows its error, if any. */
    private ejecutar<T>(accion: Observable<T>, alTerminar: (resultado: T) => void): void {
        this.ocupado.set(true);
        this.error.set(null);
        this.aviso.set(null);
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
