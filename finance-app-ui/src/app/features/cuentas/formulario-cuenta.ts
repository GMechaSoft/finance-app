import { ChangeDetectionStrategy, Component, inject, input, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { errorDeCampo, mensajeDeError } from '../../core/errores';
import {
    hoyIso,
    MONEDA,
    nombreCompleto,
    opciones,
    textoOpcional,
    TIPO_CUENTA,
    TIPO_ENTIDAD,
} from '../../core/formato';
import { Cuenta, EntidadFinanciera, Moneda, Persona, TipoCuenta } from '../../core/modelos';
import { slugsDeCuentas } from '../../core/slugs';
import { dosDecimales, textoObligatorio } from '../../core/validadores';
import { Cuentas } from '../../services/cuentas';
import { Personas } from '../../services/personas';

/** Creates an account, or edits the one whose URL segment is given. */
@Component({
    selector: 'app-formulario-cuenta',
    imports: [ReactiveFormsModule, RouterLink],
    templateUrl: './formulario-cuenta.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FormularioCuenta implements OnInit {
    private readonly cuentas = inject(Cuentas);
    private readonly personas = inject(Personas);
    private readonly router = inject(Router);
    private readonly fb = inject(FormBuilder);

    /** Segment of the account to edit; missing to create one. */
    readonly slug = input<string>();

    protected readonly form = this.fb.group({
        personaId: this.fb.control<string | null>(null, Validators.required),
        nombre: this.fb.nonNullable.control('', [
            textoObligatorio,
            Validators.minLength(4),
            Validators.maxLength(50),
        ]),
        tipo: this.fb.nonNullable.control<TipoCuenta>(TipoCuenta.Debito),
        idEntidadFinanciera: this.fb.control<string | null>(null, Validators.required),
        moneda: this.fb.nonNullable.control<Moneda>(Moneda.COP),
        saldo: this.fb.control<number | null>(0, [Validators.required, dosDecimales]),
        fechaCorte: this.fb.nonNullable.control(hoyIso(), Validators.required),
        observacion: this.fb.nonNullable.control('', Validators.maxLength(250)),
    });
    protected readonly titulares = signal<Persona[]>([]);
    protected readonly entidades = signal<{ tipo: string; entidades: EntidadFinanciera[] }[]>([]);
    protected readonly existente = signal<Cuenta | null>(null);
    protected readonly cargando = signal(true);
    protected readonly enviando = signal(false);
    protected readonly error = signal<string | null>(null);
    protected readonly tipos = opciones(TIPO_CUENTA);
    protected readonly monedas = opciones(MONEDA).reverse();
    protected readonly errorDe = errorDeCampo;
    protected readonly nombreCompleto = nombreCompleto;

    ngOnInit(): void {
        forkJoin({
            personas: this.personas.listar(),
            entidades: this.cuentas.entidades(),
            cuentas: this.cuentas.listar(),
        }).subscribe({
            next: ({ personas, entidades, cuentas }) => {
                this.titulares.set(personas);
                this.entidades.set(
                    opciones(TIPO_ENTIDAD).map(({ valor, etiqueta }) => ({
                        tipo: etiqueta,
                        entidades: entidades.filter((e) => e.tipo === valor),
                    })),
                );
                if (this.slug() === undefined) this.preparar(personas);
                else this.editar(cuentas);
                this.cargando.set(false);
            },
            error: (error: unknown) => {
                this.error.set(mensajeDeError(error));
                this.cargando.set(false);
            },
        });
    }

    protected guardar(): void {
        this.form.markAllAsTouched();
        if (this.form.invalid || this.enviando()) return;

        const { personaId, idEntidadFinanciera, saldo, ...resto } = this.form.getRawValue();
        // Already validated as required; the check is for the compiler.
        if (personaId === null || idEntidadFinanciera === null || saldo === null) return;

        this.enviando.set(true);
        this.error.set(null);
        this.cuentas
            .guardar(
                {
                    ...resto,
                    personaId,
                    idEntidadFinanciera,
                    saldo,
                    observacion: textoOpcional(resto.observacion),
                },
                this.existente()?.id,
            )
            .subscribe({
                next: () => void this.router.navigateByUrl('/cuentas'),
                error: (error: unknown) => {
                    this.error.set(mensajeDeError(error));
                    this.enviando.set(false);
                },
            });
    }

    private preparar(personas: Persona[]): void {
        if (personas.length === 1) this.form.controls.personaId.setValue(personas[0].id);
    }

    private editar(cuentas: Cuenta[]): void {
        const slugs = slugsDeCuentas(cuentas);
        const cuenta = cuentas.find((c) => slugs.get(c.id) === this.slug());
        if (cuenta === undefined) {
            this.error.set('No existe esa cuenta.');
            return;
        }
        this.existente.set(cuenta);
        this.form.reset({ ...cuenta, observacion: cuenta.observacion ?? '' });
    }
}
