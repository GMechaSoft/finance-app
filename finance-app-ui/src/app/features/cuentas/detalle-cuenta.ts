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
import { forkJoin, Observable, switchMap } from 'rxjs';
import { describirClasificacion } from '../../core/clasificacion';
import { mensajeDeError } from '../../core/errores';
import { formatearFecha, formatearImporte, TIPO_CUENTA } from '../../core/formato';
import { Cuenta, EntidadFinanciera, Nota, TipoNota } from '../../core/modelos';
import { slugsDeCuentas } from '../../core/slugs';
import { CategoriasYConceptos, Clasificacion } from '../../services/clasificacion';
import { Cuentas } from '../../services/cuentas';
import { Notas } from '../../services/notas';
import { FormularioNota } from './formulario-nota';
import { FormularioTransferencia } from './formulario-transferencia';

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
    private readonly router = inject(Router);

    /** URL segment of the account (see `slugsDeCuentas`). */
    readonly slug = input.required<string>();

    protected readonly cuenta = signal<Cuenta | null>(null);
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
        const entidad = this.entidades().find((e) => e.id === cuenta.idEntidadFinanciera);
        return {
            saldo: formatearImporte(cuenta.saldo, cuenta.moneda),
            saldoInicial: formatearImporte(cuenta.saldoInicial, cuenta.moneda),
            tipo: TIPO_CUENTA[cuenta.tipo],
            entidad: entidad?.nombre,
            fechaCorte: formatearFecha(cuenta.fechaCorte),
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
                    return this.leer(cuenta.id);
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
            this.cuenta.set(recalculada);
            this.aviso.set(
                recalculada.saldo === cuenta.saldo
                    ? 'El saldo ya coincide con los movimientos.'
                    : `Saldo corregido: era ${formatearImporte(cuenta.saldo, cuenta.moneda)}.`,
            );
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
        this.refrescar(cuenta.id);
    }

    protected eliminarNota(cuenta: Cuenta, nota: Nota): void {
        const pregunta =
            nota.transferenciaId === null
                ? '¿Eliminar este movimiento? El saldo se ajusta.'
                : '¿Eliminar esta transferencia? Se elimina en las dos cuentas y sus saldos se ajustan.';
        if (!confirm(pregunta)) return;
        this.ejecutar(this.notas.eliminar(nota.id), () => {
            if (this.enFormulario()?.id === nota.id) this.enFormulario.set(undefined);
            this.refrescar(cuenta.id);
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

    private refrescar(id: string): void {
        this.ejecutar(this.leer(id), (datos) => this.mostrar(datos));
    }

    private leer(id: string): Observable<{ cuenta: Cuenta; notas: Nota[] }> {
        return forkJoin({ cuenta: this.cuentas.obtener(id), notas: this.cuentas.notas(id) });
    }

    private mostrar({ cuenta, notas }: { cuenta: Cuenta; notas: Nota[] }): void {
        this.cuenta.set(cuenta);
        this.listaDeNotas.set(notas);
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
